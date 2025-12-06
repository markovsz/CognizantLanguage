using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddComposedGoogleAndLibreTranslateOption : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TranslationSource",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("0f4e438f-1d03-4043-a239-59a064238437"), "ComposedGoogleAndLibreTranslate" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TranslationSource",
                keyColumn: "Id",
                keyValue: new Guid("0f4e438f-1d03-4043-a239-59a064238437"));
        }
    }
}
