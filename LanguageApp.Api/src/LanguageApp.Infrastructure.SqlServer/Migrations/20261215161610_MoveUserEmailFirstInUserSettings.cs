using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class MoveUserEmailFirstInUserSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server can't reorder columns, so rebuild the table with UserEmail first
            migrationBuilder.DropPrimaryKey(name: "PK_UserSettings", table: "UserSettings");
            migrationBuilder.RenameTable(name: "UserSettings", newName: "UserSettings_Old");

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    AudioLoudness = table.Column<double>(type: "float", nullable: false),
                    AutoPlayAudio = table.Column<bool>(type: "bit", nullable: false),
                    DaysAfterLastLearn = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
                    Language1Tag = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Language2Tag = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SuccessfulAttemptsToLearn = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    VocabularyBatchSize = table.Column<int>(type: "int", nullable: false, defaultValue: 50)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.UserEmail);
                });

            migrationBuilder.Sql(@"INSERT INTO UserSettings (UserEmail, AudioLoudness, AutoPlayAudio, DaysAfterLastLearn, Language1Tag, Language2Tag, SuccessfulAttemptsToLearn, VocabularyBatchSize)
SELECT UserEmail, AudioLoudness, AutoPlayAudio, DaysAfterLastLearn, Language1Tag, Language2Tag, SuccessfulAttemptsToLearn, VocabularyBatchSize FROM UserSettings_Old");

            migrationBuilder.DropTable(name: "UserSettings_Old");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Column order is cosmetic; nothing to undo
        }
    }
}
