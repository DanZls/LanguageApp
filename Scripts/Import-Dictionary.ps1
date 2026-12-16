<#
.SYNOPSIS
  Loads a dictionary CSV (and optionally its audio) into the Dictionaries / Pronunciations tables.
  Existing rows of the same dictionary are replaced. Needs `az login` (Azure AD token for the database).

.EXAMPLE
  ./Import-Dictionary.ps1 -Dictionary RussianGerman.GermanFrequencyList `
    -AudioFolder ../LanguageApp.Api/Resources/Pronunciations/GermanRussian.GermanFrequencyList

  Audio files must be named "<TranslationId>#<Translation>.mp3"; entries without such a file get no audio.
#>
param(
  [Parameter(Mandatory)] [string] $Dictionary,
  [string] $CsvFile,
  [string] $AudioFolder,
  [string] $AppSettings,
  [int] $AudioChunkSize = 500
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
if (-not $CsvFile) { $CsvFile = Join-Path $root "../LanguageApp.Api/Resources/Dictionaries/$Dictionary.csv" }
if (-not $AppSettings) { $AppSettings = Join-Path $root '../LanguageApp.Api/src/LanguageApp.Api/appsettings.json' }
Add-Type -AssemblyName System.Data

# Connection string from the API settings, with Azure AD auth replaced by an access token
$cs = (Get-Content $AppSettings -Raw -Encoding UTF8 | ConvertFrom-Json).ConnectionStrings.LanguageAppDatabaseConnectionString
$cs = ($cs -split ';' | Where-Object { $_ -and $_ -notmatch '^\s*Authentication\s*=' }) -join ';'
$token = (az account get-access-token --resource https://database.windows.net/ --query accessToken -o tsv).Trim()
$conn = New-Object System.Data.SqlClient.SqlConnection($cs)
$conn.AccessToken = $token
$conn.Open()

function Clean([string] $value) {
  $value = $value.Trim()
  if ($value.Length -ge 2 -and $value.StartsWith('[') -and $value.EndsWith(']')) { $value = $value.Substring(1, $value.Length - 2).Trim() }
  if ($value.Length -eq 0) { return [DBNull]::Value }
  return $value
}

function Bulk-Insert($table, $dataTable) {
  $bulk = New-Object System.Data.SqlClient.SqlBulkCopy($conn)
  $bulk.DestinationTableName = $table
  $bulk.BulkCopyTimeout = 600
  foreach ($c in $dataTable.Columns) { [void]$bulk.ColumnMappings.Add($c.ColumnName, $c.ColumnName) }
  $bulk.WriteToServer($dataTable)
  $bulk.Close()
}

function Run-Sql($sql, $name) {
  $cmd = $conn.CreateCommand(); $cmd.CommandText = $sql; $cmd.CommandTimeout = 600
  [void]$cmd.Parameters.AddWithValue('@name', $name)
  [void]$cmd.ExecuteNonQuery()
}

Run-Sql 'DELETE FROM Pronunciations WHERE DictionaryName = @name; DELETE FROM Dictionaries WHERE DictionaryName = @name' $Dictionary

# Words
$rows = Import-Csv -Path $CsvFile -Encoding UTF8
$dt = New-Object System.Data.DataTable
foreach ($col in 'DictionaryName', 'Term', 'TermWordForms', 'TermExample', 'Translation', 'TranslationWordForms', 'TranslationExample') { [void]$dt.Columns.Add($col, [string]) }
[void]$dt.Columns.Add('TranslationId', [int])
foreach ($r in $rows) {
  $dr = $dt.NewRow()
  $dr['DictionaryName'] = $Dictionary
  $dr['TranslationId'] = [int]$r.TranslationId
  $dr['Term'] = $r.Term
  $dr['Translation'] = $r.Translation
  foreach ($col in 'TermWordForms', 'TermExample', 'TranslationWordForms', 'TranslationExample') {
    $dr[$col] = if ($r.PSObject.Properties[$col]) { Clean $r.$col } else { [DBNull]::Value }
  }
  $dt.Rows.Add($dr)
}
Bulk-Insert 'Dictionaries' $dt
"Dictionaries: $($rows.Count) rows"

# Audio of the translation term, in chunks to keep memory low
if ($AudioFolder) {
  $files = @{}
  Get-ChildItem -Path $AudioFolder -Filter *.mp3 | ForEach-Object { $files[$_.Name] = $_.FullName }
  $pt = $null; $added = 0; $total = 0
  function New-AudioTable {
    $t = New-Object System.Data.DataTable
    [void]$t.Columns.Add('DictionaryName', [string]); [void]$t.Columns.Add('TranslationId', [int]); [void]$t.Columns.Add('Pronunciation', [byte[]])
    return , $t
  }
  $pt = New-AudioTable
  foreach ($r in $rows) {
    $path = $files["$($r.TranslationId)#$($r.Translation).mp3"]
    if (-not $path) { continue }
    $dr = $pt.NewRow()
    $dr['DictionaryName'] = $Dictionary; $dr['TranslationId'] = [int]$r.TranslationId; $dr['Pronunciation'] = [System.IO.File]::ReadAllBytes($path)
    $pt.Rows.Add($dr); $total++
    if ($pt.Rows.Count -ge $AudioChunkSize) { Bulk-Insert 'Pronunciations' $pt; $pt = New-AudioTable }
  }
  if ($pt.Rows.Count -gt 0) { Bulk-Insert 'Pronunciations' $pt }
  "Pronunciations: $total of $($rows.Count) entries have audio"
}
$conn.Close()
