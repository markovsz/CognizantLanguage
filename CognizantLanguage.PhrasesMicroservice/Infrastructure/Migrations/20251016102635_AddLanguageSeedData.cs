using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddLanguageSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Language",
                columns: new[] { "Id", "Name", "ShortName" },
                values: new object[] { new Guid("0e05b8db-ea31-4d6c-8937-bd1aa8964953"), "English", "en" });

            migrationBuilder.InsertData(
                table: "Language",
                columns: new[] { "Id", "Name", "ShortName" },
                values: new object[] { new Guid("8c83aed7-0ad6-44e7-8635-7c2ef3b00817"), "Russian", "ru" });

            migrationBuilder.InsertData(
                table: "Language",
                columns: new[] { "Id", "Name", "ShortName" },
                values: new object[] { new Guid("92b2ae29-dfb2-45ec-9780-04ce7ce45543"), "Spanish", "es" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Language",
                keyColumn: "Id",
                keyValue: new Guid("0e05b8db-ea31-4d6c-8937-bd1aa8964953"));

            migrationBuilder.DeleteData(
                table: "Language",
                keyColumn: "Id",
                keyValue: new Guid("8c83aed7-0ad6-44e7-8635-7c2ef3b00817"));

            migrationBuilder.DeleteData(
                table: "Language",
                keyColumn: "Id",
                keyValue: new Guid("92b2ae29-dfb2-45ec-9780-04ce7ce45543"));
        }
    }
}
