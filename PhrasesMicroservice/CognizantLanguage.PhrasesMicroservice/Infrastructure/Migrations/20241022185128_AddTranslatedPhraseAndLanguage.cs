using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddTranslatedPhraseAndLanguage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TranslatedPhrase",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhraseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceLanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetLanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Translation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TranslationSource = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranslatedPhrase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TranslatedPhrase_Language_SourceLanguageId",
                        column: x => x.SourceLanguageId,
                        principalTable: "Language",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TranslatedPhrase_Language_TargetLanguageId",
                        column: x => x.TargetLanguageId,
                        principalTable: "Language",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TranslatedPhrase_Phrase_PhraseId",
                        column: x => x.PhraseId,
                        principalTable: "Phrase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TranslatedPhrase_PhraseId",
                table: "TranslatedPhrase",
                column: "PhraseId");

            migrationBuilder.CreateIndex(
                name: "IX_TranslatedPhrase_SourceLanguageId",
                table: "TranslatedPhrase",
                column: "SourceLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_TranslatedPhrase_TargetLanguageId",
                table: "TranslatedPhrase",
                column: "TargetLanguageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TranslatedPhrase");

            migrationBuilder.DropTable(
                name: "Language");
        }
    }
}
