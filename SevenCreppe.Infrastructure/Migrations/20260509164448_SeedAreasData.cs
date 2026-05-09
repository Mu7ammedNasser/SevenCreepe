using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SevenCreppe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedAreasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Areas",
                columns: new[] { "Id", "IsActive", "Name", "ShippingPrice" },
                values: new object[,]
                {
                    { 1, true, "مترو سيتي", 10m },
                    { 2, true, "شارع الانصاري والمستقبل", 15m },
                    { 3, true, "شارع مكة", 25m },
                    { 4, true, "تقسيم شمال سيناء", 25m },
                    { 5, true, "الشطر السادس والشطر السابع والشطر التامن والشطرالعاشر", 30m },
                    { 6, true, "المعراج العلوي", 30m },
                    { 7, true, "المعراج السفلي", 35m },
                    { 8, true, "بيتشو", 35m },
                    { 9, true, "تيجان", 35m },
                    { 10, true, "بفاريا", 40m },
                    { 11, true, "تبارك", 40m },
                    { 12, true, "نادي وادي دجله", 30m },
                    { 13, true, "شارع الزهراء الرائيسي", 30m },
                    { 14, true, "شارع الجزاير", 45m },
                    { 15, true, "صقر", 45m },
                    { 16, true, "دجله", 40m },
                    { 17, true, "نيركو", 35m },
                    { 18, true, "سكنات المعادي", 40m },
                    { 19, true, "السعادة", 35m },
                    { 20, true, "جراند سيتي", 35m },
                    { 21, true, "اشجار دارنا", 35m },
                    { 22, true, "شارع النصر", 40m },
                    { 23, true, "الاسلكي", 40m },
                    { 24, true, "امداد الامل", 35m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 24);
        }
    }
}
