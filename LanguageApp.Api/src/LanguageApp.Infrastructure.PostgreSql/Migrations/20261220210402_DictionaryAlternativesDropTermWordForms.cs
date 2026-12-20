using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class DictionaryAlternativesDropTermWordForms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Idempotent: the Neon database was already changed by hand before this migration existed
            migrationBuilder.Sql(@"ALTER TABLE ""Dictionaries"" DROP COLUMN IF EXISTS ""TermWordForms"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Dictionaries"" ADD COLUMN IF NOT EXISTS ""TranslationAlternatives"" text[] NOT NULL DEFAULT '{}';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""Dictionaries"" DROP COLUMN IF EXISTS ""TranslationAlternatives"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Dictionaries"" ADD COLUMN IF NOT EXISTS ""TermWordForms"" text;");
        }
    }
}
