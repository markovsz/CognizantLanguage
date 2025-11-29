using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class RemoveMemorizedPhraseToPhraseRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemorizedPhrase_Phrase_PhraseId",
                table: "MemorizedPhrase");

            migrationBuilder.DropIndex(
                name: "IX_MemorizedPhrase_PhraseId",
                table: "MemorizedPhrase");

            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("a0e33eae-e2ac-4a60-9583-41ab75182f95"));

            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("ebe8be51-d4f5-42a7-a1e4-c837fff6a420"));

            migrationBuilder.DropColumn(
                name: "PhraseId",
                table: "MemorizedPhrase");

            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("3b98bc17-ebcb-4e0f-ac50-ca4bd12eca32"), "LibreTranslate" });

            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("e7d13e15-59e4-44a9-a6a1-b1bbdc68dfee"), "Custom" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("3b98bc17-ebcb-4e0f-ac50-ca4bd12eca32"));

            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("e7d13e15-59e4-44a9-a6a1-b1bbdc68dfee"));

            migrationBuilder.AddColumn<Guid>(
                name: "PhraseId",
                table: "MemorizedPhrase",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("a0e33eae-e2ac-4a60-9583-41ab75182f95"), "Custom" });

            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("ebe8be51-d4f5-42a7-a1e4-c837fff6a420"), "LibreTranslate" });

            migrationBuilder.CreateIndex(
                name: "IX_MemorizedPhrase_PhraseId",
                table: "MemorizedPhrase",
                column: "PhraseId");

            migrationBuilder.AddForeignKey(
                name: "FK_MemorizedPhrase_Phrase_PhraseId",
                table: "MemorizedPhrase",
                column: "PhraseId",
                principalTable: "Phrase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
