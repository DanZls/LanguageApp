using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class MoveDictionariesToResources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Dictionaries and pronunciations now live in the Resources folder. Learning progress referred to the
            // old Translations ids, so it is cleared and starts over, keyed by (user, dictionary, TranslationId).
            migrationBuilder.Sql("DELETE FROM TranslationLearningInfoTable");

            migrationBuilder.DropForeignKey(name: "FK_TranslationLearningInfoTable_Translations_TranslationId", table: "TranslationLearningInfoTable");
            migrationBuilder.DropTable(name: "Pronunciations");
            migrationBuilder.DropTable(name: "Translations");

            migrationBuilder.DropIndex(name: "IX_TranslationLearningInfoTable_TranslationId", table: "TranslationLearningInfoTable");
            migrationBuilder.DropIndex(name: "IX_TranslationLearningInfoTable_UserEmail_TranslationId", table: "TranslationLearningInfoTable");

            migrationBuilder.AlterColumn<string>(
                name: "DictionaryName",
                table: "TranslationLearningInfoTable",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TranslationLearningInfoTable_UserEmail_DictionaryName_TranslationId",
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true)
                .Annotation("SqlServer:Include", new[] { "LearnMeter", "LastViewAt", "LastLearnAt" });

            // UserSettings: the language pair is replaced by DictionaryName (rebuilt so the column is in position 2)
            migrationBuilder.DropPrimaryKey(name: "PK_UserSettings", table: "UserSettings");
            migrationBuilder.RenameTable(name: "UserSettings", newName: "UserSettings_Old");

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AutoPlayAudio = table.Column<bool>(type: "bit", nullable: false),
                    AudioLoudness = table.Column<double>(type: "float", nullable: false),
                    VocabularyBatchSize = table.Column<int>(type: "int", nullable: false, defaultValue: 50),
                    SuccessfulAttemptsToLearn = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    DaysAfterLastLearn = table.Column<int>(type: "int", nullable: false, defaultValue: 3)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.UserEmail);
                });

            migrationBuilder.Sql(@"INSERT INTO UserSettings (UserEmail, DictionaryName, AutoPlayAudio, AudioLoudness, VocabularyBatchSize, SuccessfulAttemptsToLearn, DaysAfterLastLearn)
SELECT UserEmail, 'GermanRussian.GermanFrequencyList', AutoPlayAudio, AudioLoudness, VocabularyBatchSize, SuccessfulAttemptsToLearn, DaysAfterLastLearn FROM UserSettings_Old");

            migrationBuilder.DropTable(name: "UserSettings_Old");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("Not reversible: Translations and Pronunciations are no longer in the database. Restore from DatabaseBackup.");
        }
    }
}
