using System.Globalization;
using System.Text.RegularExpressions;
using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace LanguageApp.Infrastructure.Resources;

/// <summary>
/// Reads dictionaries from Resources/Dictionaries/&lt;name&gt;.csv and audio from
/// Resources/Pronunciations/&lt;name&gt;/&lt;TranslationId&gt;#&lt;word&gt;.mp3. The files are loaded once, on first use.
/// </summary>
internal sealed partial class DictionaryCatalog : IDictionaryCatalog {
	private readonly Lazy<Loaded> loaded;

	public DictionaryCatalog(IConfiguration configuration) {
		loaded = new Lazy<Loaded>(() => Load(ResolveResourcesPath(configuration["Resources:Path"])), LazyThreadSafetyMode.ExecutionAndPublication);
	}

	public IReadOnlyList<string> DictionaryNames => loaded.Value.Names;

	public IReadOnlyList<DictionaryEntry>? GetEntries(string dictionaryName) =>
		loaded.Value.Entries.GetValueOrDefault(dictionaryName);

	public byte[]? GetPronunciation(string dictionaryName, int translationId) =>
		loaded.Value.Audio.TryGetValue(dictionaryName, out Dictionary<int, string>? files) && files.TryGetValue(translationId, out string? path)
			? File.ReadAllBytes(path)
			: null;

	private static Loaded Load(string resourcesPath) {
		string dictionariesPath = Path.Combine(resourcesPath, "Dictionaries");
		string pronunciationsPath = Path.Combine(resourcesPath, "Pronunciations");

		List<string> names = [];
		Dictionary<string, DictionaryEntry[]> entries = [];
		Dictionary<string, Dictionary<int, string>> audio = [];
		foreach (string file in Directory.GetFiles(dictionariesPath, "*.csv").OrderBy(f => f, StringComparer.Ordinal)) {
			string name = Path.GetFileNameWithoutExtension(file);
			names.Add(name);
			entries[name] = ReadEntries(file);

			// The audio is of the German word: a dictionary without its own folder (e.g. RussianGerman.X)
			// uses the folder of the mirrored dictionary (GermanRussian.X)
			string? folder = new[] { name, Mirror(name) }
				.Select(n => Path.Combine(pronunciationsPath, n))
				.FirstOrDefault(Directory.Exists);
			if (folder != null)
				audio[name] = IndexAudio(folder);
		}
		return new Loaded(names, entries.ToDictionary(e => e.Key, e => (IReadOnlyList<DictionaryEntry>)e.Value), audio);
	}

	private static DictionaryEntry[] ReadEntries(string file) {
		List<string[]> rows = CsvReader.Read(File.ReadAllText(file));
		string[] header = rows[0];
		int Col(string column) => Array.IndexOf(header, column);
		int id = Col("TranslationId"), term = Col("Term"), termForms = Col("TermWordForms"), termExample = Col("TermExample"),
			translation = Col("Translation"), translationForms = Col("TranslationWordForms"), translationExample = Col("TranslationExample");
		if (id < 0 || term < 0 || translation < 0)
			throw new InvalidOperationException($"Dictionary '{file}' must have TranslationId, Term and Translation columns.");

		string? Value(string[] row, int col) => col >= 0 && col < row.Length ? Clean(row[col]) : null;

		return rows.Skip(1)
			.Select(row => new DictionaryEntry {
				TranslationId = int.Parse(row[id], CultureInfo.InvariantCulture),
				Term = row[term],
				TermWordForms = Value(row, termForms),
				TermExample = Value(row, termExample),
				Translation = row[translation],
				TranslationWordForms = Value(row, translationForms),
				TranslationExample = Value(row, translationExample),
			})
			.OrderBy(entry => entry.TranslationId)
			.ToArray();
	}

	/// <summary>Empty values and empty lists ("[]") become null; "[a b]" becomes "a b".</summary>
	private static string? Clean(string value) {
		value = value.Trim();
		if (value.Length >= 2 && value[0] == '[' && value[^1] == ']')
			value = value[1..^1].Trim();
		return value.Length == 0 ? null : value;
	}

	private static Dictionary<int, string> IndexAudio(string folder) {
		Dictionary<int, string> files = [];
		foreach (string file in Directory.EnumerateFiles(folder, "*.mp3")) {
			string fileName = Path.GetFileName(file);
			int separator = fileName.IndexOf('#');
			if (separator > 0 && int.TryParse(fileName.AsSpan(0, separator), CultureInfo.InvariantCulture, out int id))
				files[id] = file;
		}
		return files;
	}

	/// <summary>"RussianGerman.List" -> "GermanRussian.List".</summary>
	private static string Mirror(string name) {
		Match match = LanguagePair().Match(name);
		return match.Success ? $"{match.Groups[2].Value}{match.Groups[1].Value}.{match.Groups[3].Value}" : name;
	}

	[GeneratedRegex(@"^([A-Z][a-z]+)([A-Z][a-z]+)\.(.+)$")]
	private static partial Regex LanguagePair();

	/// <summary>Configured path, otherwise the nearest "Resources" folder (with Dictionaries) above the application.</summary>
	private static string ResolveResourcesPath(string? configured) {
		if (!string.IsNullOrWhiteSpace(configured))
			return configured;

		for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir != null; dir = dir.Parent) {
			string candidate = Path.Combine(dir.FullName, "Resources");
			if (Directory.Exists(Path.Combine(candidate, "Dictionaries")))
				return candidate;
		}
		throw new DirectoryNotFoundException("Resources folder not found. Set Resources:Path in configuration.");
	}

	private sealed record Loaded(
		IReadOnlyList<string> Names,
		Dictionary<string, IReadOnlyList<DictionaryEntry>> Entries,
		Dictionary<string, Dictionary<int, string>> Audio);
}
