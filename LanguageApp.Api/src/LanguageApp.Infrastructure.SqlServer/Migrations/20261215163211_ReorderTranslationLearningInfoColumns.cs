using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class ReorderTranslationLearningInfoColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server can't reorder columns, so rebuild the table
            migrationBuilder.DropForeignKey(
                name: "FK_TranslationLearningInfoTable_Translations_TranslationId",
                table: "TranslationLearningInfoTable");
            migrationBuilder.DropPrimaryKey(name: "PK_TranslationLearningInfoTable", table: "TranslationLearningInfoTable");
            migrationBuilder.DropIndex(name: "IX_TranslationLearningInfoTable_UserEmail_TranslationId", table: "TranslationLearningInfoTable");
            migrationBuilder.DropIndex(name: "IX_TranslationLearningInfoTable_TranslationId", table: "TranslationLearningInfoTable");
            migrationBuilder.RenameTable(name: "TranslationLearningInfoTable", newName: "TranslationLearningInfoTable_Old");

            migrationBuilder.CreateTable(
                name: "TranslationLearningInfoTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranslationId = table.Column<int>(type: "int", nullable: false),
                    LearnMeter = table.Column<int>(type: "int", nullable: false),
                    LastViewAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastLearnAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranslationLearningInfoTable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TranslationLearningInfoTable_Translations_TranslationId",
                        column: x => x.TranslationId,
                        principalTable: "Translations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"SET IDENTITY_INSERT TranslationLearningInfoTable ON;
INSERT INTO TranslationLearningInfoTable (Id, UserEmail, DictionaryName, TranslationId, LearnMeter, LastViewAt, LastLearnAt)
SELECT Id, UserEmail, DictionaryName, TranslationId, LearnMeter, LastViewAt, LastLearnAt FROM TranslationLearningInfoTable_Old;
SET IDENTITY_INSERT TranslationLearningInfoTable OFF;");

            migrationBuilder.DropTable(name: "TranslationLearningInfoTable_Old");

            migrationBuilder.CreateIndex(
                name: "IX_TranslationLearningInfoTable_TranslationId",
                table: "TranslationLearningInfoTable",
                column: "TranslationId");

            migrationBuilder.CreateIndex(
                name: "IX_TranslationLearningInfoTable_UserEmail_TranslationId",
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserEmail", "TranslationId" })
                .Annotation("SqlServer:Include", new[] { "LastViewAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Column order is cosmetic; nothing to undo
        }
    }
}
