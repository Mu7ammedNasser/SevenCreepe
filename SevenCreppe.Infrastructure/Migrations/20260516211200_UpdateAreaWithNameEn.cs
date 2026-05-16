using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SevenCreppe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAreaWithNameEn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Areas",
                newName: "NameEn");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Areas",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مترو سيتي", "Metro City" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شارع الانصاري والمستقبل", "Al-Ansari and Al-Mustaqbal St." });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شارع مكة", "Mecca St." });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تقسيم شمال سيناء", "North Sinai Division" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الشطر السادس والشطر السابع والشطر التامن والشطرالعاشر", "Sector 6, 7, 8 and 10" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المعراج العلوي", "Upper Maaraj" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المعراج السفلي", "Lower Maaraj" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "بيتشو", "Beacho" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تيجان", "Tijan" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "بفاريا", "Bavaria" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تبارك", "Tabarak" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "نادي وادي دجله", "Wadi Degla Club" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شارع الزهراء الرائيسي", "Zahraa Main St." });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شارع الجزاير", "Algeria St." });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "صقر", "Sakr" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "دجله", "Degla" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "نيركو", "Nerco" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "سكنات المعادي", "Maadi Housing" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "السعادة", "El Saada" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "جراند سيتي", "Grand City" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اشجار دارنا", "Ashgar Darna" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شارع النصر", "El Nasr St." });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الاسلكي", "Laselky" });

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "امداد الامل", "Emdad Al-Amal" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Areas");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Areas",
                newName: "Name");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "مترو سيتي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "شارع الانصاري والمستقبل");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "شارع مكة");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "تقسيم شمال سيناء");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "الشطر السادس والشطر السابع والشطر التامن والشطرالعاشر");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "المعراج العلوي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "المعراج السفلي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "بيتشو");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "تيجان");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 10,
                column: "Name",
                value: "بفاريا");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "تبارك");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 12,
                column: "Name",
                value: "نادي وادي دجله");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 13,
                column: "Name",
                value: "شارع الزهراء الرائيسي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 14,
                column: "Name",
                value: "شارع الجزاير");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "صقر");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 16,
                column: "Name",
                value: "دجله");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "نيركو");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 18,
                column: "Name",
                value: "سكنات المعادي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 19,
                column: "Name",
                value: "السعادة");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 20,
                column: "Name",
                value: "جراند سيتي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 21,
                column: "Name",
                value: "اشجار دارنا");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 22,
                column: "Name",
                value: "شارع النصر");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 23,
                column: "Name",
                value: "الاسلكي");

            migrationBuilder.UpdateData(
                table: "Areas",
                keyColumn: "Id",
                keyValue: 24,
                column: "Name",
                value: "امداد الامل");
        }
    }
}
