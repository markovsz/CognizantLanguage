using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddTranslationSourceEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TranslationSource",
                table: "TranslatedPhrase");

            migrationBuilder.AddColumn<Guid>(
                name: "TranslationSourceId",
                table: "TranslatedPhrase",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "TranslationSource",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranslationSource", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TranslatedPhrase_TranslationSourceId",
                table: "TranslatedPhrase",
                column: "TranslationSourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_TranslatedPhrase_TranslationSource_TranslationSourceId",
                table: "TranslatedPhrase",
                column: "TranslationSourceId",
                principalTable: "TranslationSource",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TranslatedPhrase_TranslationSource_TranslationSourceId",
                table: "TranslatedPhrase");

            migrationBuilder.DropTable(
                name: "TranslationSource");

            migrationBuilder.DropIndex(
                name: "IX_TranslatedPhrase_TranslationSourceId",
                table: "TranslatedPhrase");

            migrationBuilder.DropColumn(
                name: "TranslationSourceId",
                table: "TranslatedPhrase");

            migrationBuilder.AddColumn<int>(
                name: "TranslationSource",
                table: "TranslatedPhrase",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
