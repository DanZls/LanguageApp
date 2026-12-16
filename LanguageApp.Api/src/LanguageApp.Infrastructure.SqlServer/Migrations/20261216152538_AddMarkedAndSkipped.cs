using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddMarkedAndSkipped : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Marked",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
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
                    table.PrimaryKey("PK_Marked", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skipped",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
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
                    table.PrimaryKey("PK_Skipped", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Marked_UserEmail_DictionaryName_TranslationId",
                table: "Marked",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Skipped_UserEmail_DictionaryName_TranslationId",
                table: "Skipped",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Marked");

            migrationBuilder.DropTable(
                name: "Skipped");
        }
    }
}
