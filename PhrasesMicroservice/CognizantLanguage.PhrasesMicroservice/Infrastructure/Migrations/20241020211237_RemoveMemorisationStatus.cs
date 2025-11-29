using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class RemoveMemorisationStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Phrase_MemorisationStatus_MemorisationStatusId",
                table: "Phrase");

            migrationBuilder.DropTable(
                name: "MemorisationStatus");

            migrationBuilder.DropIndex(
                name: "IX_Phrase_MemorisationStatusId",
                table: "Phrase");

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

            migrationBuilder.DropColumn(
                name: "MemorisationStatusId",
                table: "Phrase");

            migrationBuilder.InsertData(
                table: "PhraseType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("047b0335-701d-483a-be09-8246c04ff6dc"), "Conjunction" },
                    { new Guid("6deb6ffc-9ee9-4531-9b6f-cf7c4c436d34"), "Interjections" },
                    { new Guid("79b14a19-a8da-404f-bdcb-ad89c3535076"), "Adverb" },
                    { new Guid("8f28dcc5-c0a3-41aa-974f-7fc70faa2985"), "Preposition" },
                    { new Guid("93c6a3cb-c75f-4ed5-b9e7-c8e5628cdc37"), "Adjective" },
                    { new Guid("a00b3ca3-e014-4b3a-b423-b6cfe0f6173c"), "Determiner" },
                    { new Guid("a3aa32b5-5dcc-4a7a-ac9e-0442b7dbb263"), "Verb" },
                    { new Guid("bfb08ff7-ea55-4265-820e-c3e05beaea8f"), "Noun" },
                    { new Guid("c96bedd6-112b-4dac-a4fb-5f8f60e60a49"), "Pronoun" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("047b0335-701d-483a-be09-8246c04ff6dc"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("6deb6ffc-9ee9-4531-9b6f-cf7c4c436d34"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("79b14a19-a8da-404f-bdcb-ad89c3535076"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("8f28dcc5-c0a3-41aa-974f-7fc70faa2985"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("93c6a3cb-c75f-4ed5-b9e7-c8e5628cdc37"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("a00b3ca3-e014-4b3a-b423-b6cfe0f6173c"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("a3aa32b5-5dcc-4a7a-ac9e-0442b7dbb263"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("bfb08ff7-ea55-4265-820e-c3e05beaea8f"));

            migrationBuilder.DeleteData(
                table: "PhraseType",
                keyColumn: "Id",
                keyValue: new Guid("c96bedd6-112b-4dac-a4fb-5f8f60e60a49"));

            migrationBuilder.AddColumn<Guid>(
                name: "MemorisationStatusId",
                table: "Phrase",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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

            migrationBuilder.CreateIndex(
                name: "IX_Phrase_MemorisationStatusId",
                table: "Phrase",
                column: "MemorisationStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Phrase_MemorisationStatus_MemorisationStatusId",
                table: "Phrase",
                column: "MemorisationStatusId",
                principalTable: "MemorisationStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
