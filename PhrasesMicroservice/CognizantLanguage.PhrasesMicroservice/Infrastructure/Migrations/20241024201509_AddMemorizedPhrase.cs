using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddMemorizedPhrase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MemorizedPhrase",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhraseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TranslatedPhraseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TranslatedContextPhraseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Stage = table.Column<int>(type: "int", nullable: false),
                    StageTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Commentary = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemorizedPhrase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemorizedPhrase_Phrase_PhraseId",
                        column: x => x.PhraseId,
                        principalTable: "Phrase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemorizedPhrase_TranslatedPhrase_TranslatedContextPhraseId",
                        column: x => x.TranslatedContextPhraseId,
                        principalTable: "TranslatedPhrase",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MemorizedPhrase_TranslatedPhrase_TranslatedPhraseId",
                        column: x => x.TranslatedPhraseId,
                        principalTable: "TranslatedPhrase",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemorizedPhrase_PhraseId",
                table: "MemorizedPhrase",
                column: "PhraseId");

            migrationBuilder.CreateIndex(
                name: "IX_MemorizedPhrase_TranslatedContextPhraseId",
                table: "MemorizedPhrase",
                column: "TranslatedContextPhraseId");

            migrationBuilder.CreateIndex(
                name: "IX_MemorizedPhrase_TranslatedPhraseId",
                table: "MemorizedPhrase",
                column: "TranslatedPhraseId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemorizedPhrase");
        }
    }
}
