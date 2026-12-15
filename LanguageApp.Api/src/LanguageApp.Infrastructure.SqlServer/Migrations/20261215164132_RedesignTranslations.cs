using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class RedesignTranslations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rebuild Translations: renamed/removed/added columns in a new order. Existing rows keep their Ids.
            migrationBuilder.DropForeignKey(name: "FK_Pronunciations_Translations_TranslationId", table: "Pronunciations");
            migrationBuilder.DropForeignKey(name: "FK_TranslationLearningInfoTable_Translations_TranslationId", table: "TranslationLearningInfoTable");
            migrationBuilder.DropPrimaryKey(name: "PK_Translations", table: "Translations");
            migrationBuilder.Sql("DROP INDEX IF EXISTS [IX_Translations_Language1Tag_Language2Tag_FrequencyIndex] ON [Translations]");
            migrationBuilder.RenameTable(name: "Translations", newName: "Translations_Old");

            migrationBuilder.CreateTable(
                name: "Translations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DictionaryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranslationId = table.Column<int>(type: "int", nullable: true),
                    Term = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermMeaning = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermExample = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Translation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TranslationExample = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranslationWordForms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranslationTags = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translations", x => x.Id);
                });

            migrationBuilder.Sql(@"SET IDENTITY_INSERT Translations ON;
INSERT INTO Translations (Id, TranslationId, Term, TermMeaning, Translation, TranslationWordForms, TranslationTags)
SELECT Id, FrequencyIndex, Term, TermMeaning, TermTranslation, AlternativeForms, TermTranslationTags FROM Translations_Old;
SET IDENTITY_INSERT Translations OFF;");

            migrationBuilder.DropTable(name: "Translations_Old");

            migrationBuilder.CreateIndex(
                name: "IX_Translations_TranslationId",
                table: "Translations",
                column: "TranslationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pronunciations_Translations_TranslationId",
                table: "Pronunciations",
                column: "TranslationId",
                principalTable: "Translations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TranslationLearningInfoTable_Translations_TranslationId",
                table: "TranslationLearningInfoTable",
                column: "TranslationId",
                principalTable: "Translations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("Not reversible: the removed columns (Language tags, IsFlagged, IsSkipped) are not kept. Restore from DatabaseBackup.");
        }
    }
}
