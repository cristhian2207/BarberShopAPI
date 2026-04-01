using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BarberShop.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Addingroles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "81e949b6-4e5c-4a56-9f48-ffc9cb5a5e52", "3", "Admin", "ADMIN" },
                    { "a4b8f9c2-9a0e-4f24-a678-b24530ea89d1", "1", "Cliente", "CLIENTE" },
                    { "cf365c82-eaff-4dd5-9eae-e77a9aa39f3b", "2", "Barbero", "BARBERO" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "81e949b6-4e5c-4a56-9f48-ffc9cb5a5e52");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a4b8f9c2-9a0e-4f24-a678-b24530ea89d1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cf365c82-eaff-4dd5-9eae-e77a9aa39f3b");
        }
    }
}
