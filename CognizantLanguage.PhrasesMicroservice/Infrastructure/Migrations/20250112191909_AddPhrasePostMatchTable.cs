using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddPhrasePostMatchTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhrasePostMatch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhraseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhrasePostMatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhrasePostMatch_Phrase_PhraseId",
                        column: x => x.PhraseId,
                        principalTable: "Phrase",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhrasePostMatch_PhraseId",
                table: "PhrasePostMatch",
                column: "PhraseId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhrasePostMatch");
        }
    }
}
