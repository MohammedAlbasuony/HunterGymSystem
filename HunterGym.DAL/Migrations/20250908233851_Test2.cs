using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HunterGym.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Test2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5443b75f-9659-4615-a559-6ec7126e82e2");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7cba7bf5-4b49-4d65-89a5-a3cc5a9644d4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1", "a1b2c3d4-e5f6-7890-1234-56789abcdef0", "Owner", "OWNER" },
                    { "2", "f1c5d7d4-5d2e-42d6-a93f-1c5d6d7e8f91", "Worker", "WORKER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5443b75f-9659-4615-a559-6ec7126e82e2", "22b92a68-ed5e-407f-b72d-19988af4f988", "Owner", "OWNER" },
                    { "7cba7bf5-4b49-4d65-89a5-a3cc5a9644d4", "105ff44b-ec29-4d6b-b5f1-c381584c7c8c", "Worker", "WORKER" }
                });
        }
    }
}
