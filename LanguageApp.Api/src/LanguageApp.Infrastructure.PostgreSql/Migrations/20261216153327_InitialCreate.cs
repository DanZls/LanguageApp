using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LanguageApp.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dictionaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DictionaryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "integer", nullable: false),
                    Term = table.Column<string>(type: "text", nullable: false),
                    TermWordForms = table.Column<string>(type: "text", nullable: true),
                    TermExample = table.Column<string>(type: "text", nullable: true),
                    Translation = table.Column<string>(type: "text", nullable: false),
                    TranslationWordForms = table.Column<string>(type: "text", nullable: true),
                    TranslationExample = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dictionaries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Marked",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "integer", nullable: false),
                    Term = table.Column<string>(type: "text", nullable: false),
                    TermWordForms = table.Column<string>(type: "text", nullable: true),
                    TermExample = table.Column<string>(type: "text", nullable: true),
                    Translation = table.Column<string>(type: "text", nullable: false),
                    TranslationWordForms = table.Column<string>(type: "text", nullable: true),
                    TranslationExample = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marked", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pronunciations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DictionaryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "integer", nullable: false),
                    Pronunciation = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pronunciations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skipped",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TranslationId = table.Column<int>(type: "integer", nullable: false),
                    Term = table.Column<string>(type: "text", nullable: false),
                    TermWordForms = table.Column<string>(type: "text", nullable: true),
                    TermExample = table.Column<string>(type: "text", nullable: true),
                    Translation = table.Column<string>(type: "text", nullable: false),
                    TranslationWordForms = table.Column<string>(type: "text", nullable: true),
                    TranslationExample = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skipped", x => x.Id);
                });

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
                    LastViewAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastLearnAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranslationLearningInfoTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    UserEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    DictionaryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AutoPlayAudio = table.Column<bool>(type: "boolean", nullable: false),
                    AudioLoudness = table.Column<double>(type: "double precision", nullable: false),
                    VocabularyBatchSize = table.Column<int>(type: "integer", nullable: false, defaultValue: 50),
                    SuccessfulAttemptsToLearn = table.Column<int>(type: "integer", nullable: false, defaultValue: 2),
                    DaysAfterLastLearn = table.Column<int>(type: "integer", nullable: false, defaultValue: 3)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.UserEmail);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dictionaries_DictionaryName_TranslationId",
                table: "Dictionaries",
                columns: new[] { "DictionaryName", "TranslationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Marked_UserEmail_DictionaryName_TranslationId",
                table: "Marked",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pronunciations_DictionaryName_TranslationId",
                table: "Pronunciations",
                columns: new[] { "DictionaryName", "TranslationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Skipped_UserEmail_DictionaryName_TranslationId",
                table: "Skipped",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TranslationLearningInfoTable_UserEmail_DictionaryName_Trans~",
                table: "TranslationLearningInfoTable",
                columns: new[] { "UserEmail", "DictionaryName", "TranslationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dictionaries");

            migrationBuilder.DropTable(
                name: "Marked");

            migrationBuilder.DropTable(
                name: "Pronunciations");

            migrationBuilder.DropTable(
                name: "Skipped");

            migrationBuilder.DropTable(
                name: "TranslationLearningInfoTable");

            migrationBuilder.DropTable(
                name: "UserSettings");
        }
    }
}
