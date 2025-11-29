using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class Init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MemorisationStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemorisationStatus", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "Phrase",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Translation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhraseTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemorisationStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phrase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Phrase_MemorisationStatus_MemorisationStatusId",
                        column: x => x.MemorisationStatusId,
                        principalTable: "MemorisationStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Phrase_PhraseType_PhraseTypeId",
                        column: x => x.PhraseTypeId,
                        principalTable: "PhraseType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Phrase_MemorisationStatusId",
                table: "Phrase",
                column: "MemorisationStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Phrase_PhraseTypeId",
                table: "Phrase",
                column: "PhraseTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Phrase");

            migrationBuilder.DropTable(
                name: "MemorisationStatus");

            migrationBuilder.DropTable(
                name: "PhraseType");
        }
    }
}
