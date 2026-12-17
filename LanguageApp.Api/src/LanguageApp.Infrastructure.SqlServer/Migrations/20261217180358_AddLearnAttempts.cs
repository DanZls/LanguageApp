using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server can't insert a column in the middle, so rebuild the table with LearnAttempts after LearnMeter
            const string index = "IX_TranslationLearningInfoTable_UserEmail_DictionaryName_TranslationId";
            migrationBuilder.DropPrimaryKey(name: "PK_TranslationLearningInfoTable", table: "TranslationLearningInfoTable");
            migrationBuilder.DropIndex(name: index, table: "TranslationLearningInfoTable");
            migrationBuilder.RenameTable(name: "TranslationLearningInfoTable", newName: "TranslationLearningInfoTable_Old");

            migrationBuilder.CreateTable(
                name: "TranslationLearningInfoTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "int", nullable: false),
                    LearnMeter = table.Column<int>(type: "int", nullable: false),
                    LearnAttempts = table.Column<int>(type: "int", nullable: false),
                    LastViewAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastLearnAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranslationLearningInfoTable", x => x.Id);
                });

            // Every successful learn so far counted as an attempt, so LearnMeter is a safe starting value
            migrationBuilder.Sql(@"SET IDENTITY_INSERT TranslationLearningInfoTable ON;
INSERT INTO TranslationLearningInfoTable (Id, UserEmail, DictionaryName, TranslationId, LearnMeter, LearnAttempts, LastViewAt, LastLearnAt)
SELECT Id, UserEmail, DictionaryName, TranslationId, LearnMeter, LearnMeter, LastViewAt, LastLearnAt FROM TranslationLearningInfoTable_Old;
SET IDENTITY_INSERT TranslationLearningInfoTable OFF;");

            migrationBuilder.DropTable(name: "TranslationLearningInfoTable_Old");

            migrationBuilder.CreateIndex(
                name: index,
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true)
                .Annotation("SqlServer:Include", new[] { "LearnMeter", "LastViewAt", "LastLearnAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Column order is cosmetic; only drop the new column's data
            migrationBuilder.DropColumn(name: "LearnAttempts", table: "TranslationLearningInfoTable");
        }
    }
}
