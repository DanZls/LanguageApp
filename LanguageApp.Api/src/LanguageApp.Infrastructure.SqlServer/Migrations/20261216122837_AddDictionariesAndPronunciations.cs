using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddDictionariesAndPronunciations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dictionaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DictionaryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "int", nullable: false),
                    Term = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermWordForms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TermExample = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Translation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TranslationWordForms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TranslationExample = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dictionaries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pronunciations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DictionaryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "int", nullable: false),
                    Pronunciation = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pronunciations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dictionaries_DictionaryName_TranslationId",
                table: "Dictionaries",
                columns: new[] { "DictionaryName", "TranslationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pronunciations_DictionaryName_TranslationId",
                table: "Pronunciations",
                columns: new[] { "DictionaryName", "TranslationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Dictionaries");
            migrationBuilder.DropTable(name: "Pronunciations");
        }
    }
}
