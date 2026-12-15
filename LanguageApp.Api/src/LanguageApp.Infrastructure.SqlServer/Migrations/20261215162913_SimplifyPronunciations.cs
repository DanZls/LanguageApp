using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyPronunciations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server can't reorder columns, so rebuild the table (Term and LanguageTag dropped, DictionaryName in position 2)
            migrationBuilder.DropForeignKey(name: "FK_Pronunciations_Translations_TranslationId", table: "Pronunciations");
            migrationBuilder.DropPrimaryKey(name: "PK_Pronunciations", table: "Pronunciations");
            migrationBuilder.DropIndex(name: "IX_Pronunciations_TranslationId", table: "Pronunciations");
            migrationBuilder.RenameTable(name: "Pronunciations", newName: "Pronunciations_Old");

            migrationBuilder.CreateTable(
                name: "Pronunciations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DictionaryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranslationId = table.Column<int>(type: "int", nullable: false),
                    Pronunciation = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pronunciations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pronunciations_Translations_TranslationId",
                        column: x => x.TranslationId,
                        principalTable: "Translations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"SET IDENTITY_INSERT Pronunciations ON;
INSERT INTO Pronunciations (Id, TranslationId, Pronunciation)
SELECT Id, TranslationId, Pronunciation FROM Pronunciations_Old;
SET IDENTITY_INSERT Pronunciations OFF;");

            migrationBuilder.DropTable(name: "Pronunciations_Old");

            migrationBuilder.CreateIndex(
                name: "IX_Pronunciations_TranslationId",
                table: "Pronunciations",
                column: "TranslationId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DictionaryName",
                table: "Pronunciations");

            migrationBuilder.AddColumn<string>(
                name: "LanguageTag",
                table: "Pronunciations",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Term",
                table: "Pronunciations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
