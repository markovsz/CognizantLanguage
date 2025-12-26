using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddTranslationSourceModelConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("a0e33eae-e2ac-4a60-9583-41ab75182f95"), "Custom" });

            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("ebe8be51-d4f5-42a7-a1e4-c837fff6a420"), "LibreTranslate" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("a0e33eae-e2ac-4a60-9583-41ab75182f95"));

            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("ebe8be51-d4f5-42a7-a1e4-c837fff6a420"));
        }
    }
}
