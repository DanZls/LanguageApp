using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LanguageApp.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // PostgreSQL can't insert a column in the middle, so rebuild the table with LearnAttempts after LearnMeter
            const string index = "IX_TranslationLearningInfoTable_UserEmail_DictionaryName_Trans~";
            migrationBuilder.DropPrimaryKey(name: "PK_TranslationLearningInfoTable", table: "TranslationLearningInfoTable");
            migrationBuilder.DropIndex(name: index, table: "TranslationLearningInfoTable");
            migrationBuilder.RenameTable(name: "TranslationLearningInfoTable", newName: "TranslationLearningInfoTable_Old");

            migrationBuilder.CreateTable(
                name: "TranslationLearningInfoTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "integer", nullable: false),
                    LearnMeter = table.Column<int>(type: "integer", nullable: false),
                    LearnAttempts = table.Column<int>(type: "integer", nullable: false),
                    LastViewAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastLearnAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranslationLearningInfoTable", x => x.Id);
                });

            // Every successful learn so far counted as an attempt, so LearnMeter is a safe starting value
            migrationBuilder.Sql(@"INSERT INTO ""TranslationLearningInfoTable"" (""Id"", ""UserEmail"", ""DictionaryName"", ""TranslationId"", ""LearnMeter"", ""LearnAttempts"", ""LastViewAt"", ""LastLearnAt"")
OVERRIDING SYSTEM VALUE
SELECT ""Id"", ""UserEmail"", ""DictionaryName"", ""TranslationId"", ""LearnMeter"", ""LearnMeter"", ""LastViewAt"", ""LastLearnAt"" FROM ""TranslationLearningInfoTable_Old"";
SELECT setval(pg_get_serial_sequence('""TranslationLearningInfoTable""', 'Id'), COALESCE((SELECT MAX(""Id"") FROM ""TranslationLearningInfoTable""), 1), (SELECT COUNT(*) > 0 FROM ""TranslationLearningInfoTable""));");

            migrationBuilder.DropTable(name: "TranslationLearningInfoTable_Old");

            migrationBuilder.CreateIndex(
                name: index,
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Column order is cosmetic; only drop the new column's data
            migrationBuilder.DropColumn(name: "LearnAttempts", table: "TranslationLearningInfoTable");
        }
    }
}
