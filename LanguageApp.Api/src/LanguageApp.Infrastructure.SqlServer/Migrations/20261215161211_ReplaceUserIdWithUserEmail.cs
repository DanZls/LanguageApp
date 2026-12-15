using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanguageApp.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceUserIdWithUserEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "UserSettings",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "TranslationLearningInfoTable",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            // Preserve existing data: copy each user's email into the dependent rows
            migrationBuilder.Sql("UPDATE s SET s.UserEmail = u.Email FROM UserSettings s JOIN Users u ON u.Id = s.UserId");
            migrationBuilder.Sql("UPDATE i SET i.UserEmail = u.Email FROM TranslationLearningInfoTable i JOIN Users u ON u.Id = i.UserId");

            migrationBuilder.DropForeignKey(
                name: "FK_TranslationLearningInfoTable_Users_UserId",
                table: "TranslationLearningInfoTable");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSettings_Users_UserId",
                table: "UserSettings");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserSettings",
                table: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_TranslationLearningInfoTable_UserId_TranslationId",
                table: "TranslationLearningInfoTable");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TranslationLearningInfoTable");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserSettings",
                table: "UserSettings",
                column: "UserEmail");

            migrationBuilder.CreateIndex(
                name: "IX_TranslationLearningInfoTable_UserEmail_TranslationId",
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserEmail", "TranslationId" })
                .Annotation("SqlServer:Include", new[] { "FirstLearnAt", "SecondLearnAt", "ThirdLearnAt", "LastViewAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserSettings",
                table: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_TranslationLearningInfoTable_UserEmail_TranslationId",
                table: "TranslationLearningInfoTable");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "TranslationLearningInfoTable");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "UserSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "TranslationLearningInfoTable",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserSettings",
                table: "UserSettings",
                column: "UserId");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TranslationLearningInfoTable_UserId_TranslationId",
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserId", "TranslationId" })
                .Annotation("SqlServer:Include", new[] { "FirstLearnAt", "SecondLearnAt", "ThirdLearnAt", "LastViewAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TranslationLearningInfoTable_Users_UserId",
                table: "TranslationLearningInfoTable",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSettings_Users_UserId",
                table: "UserSettings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
