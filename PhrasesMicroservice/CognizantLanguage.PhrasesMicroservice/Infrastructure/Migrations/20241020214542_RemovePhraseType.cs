using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class RemovePhraseType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Phrase_PhraseType_PhraseTypeId",
                table: "Phrase");

            migrationBuilder.DropTable(
                name: "PhraseType");

            migrationBuilder.DropIndex(
                name: "IX_Phrase_PhraseTypeId",
                table: "Phrase");

            migrationBuilder.DropColumn(
                name: "PhraseTypeId",
                table: "Phrase");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PhraseTypeId",
                table: "Phrase",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "PhraseType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhraseType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Phrase_PhraseTypeId",
                table: "Phrase",
                column: "PhraseTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Phrase_PhraseType_PhraseTypeId",
                table: "Phrase",
                column: "PhraseTypeId",
                principalTable: "PhraseType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
