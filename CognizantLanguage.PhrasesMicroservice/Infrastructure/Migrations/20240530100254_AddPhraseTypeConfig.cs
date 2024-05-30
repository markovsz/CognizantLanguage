using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class AddPhraseTypeConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PhraseType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("3d694252-0c6a-4b58-82f7-428228315f2c"), "Pronoun" },
                    { new Guid("3e8b206c-e9d3-4863-9715-38d418886c5c"), "Interjections" },
                    { new Guid("47ee10e3-d8d1-410f-987b-d51f9a97bdf7"), "Verb" },
                    { new Guid("4b3b5904-342c-40ce-bae7-dbed933b85ac"), "Adjective" },
                    { new Guid("4cff1b4f-bdc9-49b7-88a0-4cb519692318"), "Determiner" },
                    { new Guid("8af87a83-5bc5-4106-a282-5f0ebb41f200"), "Adverb" },
                    { new Guid("8fb4ca15-6daf-4252-aae9-e957be31e6d4"), "Preposition" },
                    { new Guid("a1214e9a-6e14-489c-8ad1-880cfd89e012"), "Noun" },
                    { new Guid("d3dc7f03-ead4-4e77-9baa-e6331b9189d9"), "Conjunction" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("3d694252-0c6a-4b58-82f7-428228315f2c"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("3e8b206c-e9d3-4863-9715-38d418886c5c"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("47ee10e3-d8d1-410f-987b-d51f9a97bdf7"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("4b3b5904-342c-40ce-bae7-dbed933b85ac"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("4cff1b4f-bdc9-49b7-88a0-4cb519692318"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("8af87a83-5bc5-4106-a282-5f0ebb41f200"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("8fb4ca15-6daf-4252-aae9-e957be31e6d4"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("a1214e9a-6e14-489c-8ad1-880cfd89e012"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("d3dc7f03-ead4-4e77-9baa-e6331b9189d9"));
        }
    }
}
