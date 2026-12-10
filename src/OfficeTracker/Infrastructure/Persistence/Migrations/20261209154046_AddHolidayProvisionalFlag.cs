using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfficeTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHolidayProvisionalFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_provisional",
                table: "public_holidays",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 1, 1),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 3, 19),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 3, 20),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 3, 21),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 3, 22),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 4, 23),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 1),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 19),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 26),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 27),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 28),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 29),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 5, 30),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 7, 15),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 8, 30),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 10, 28),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2026, 10, 29),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 1, 1),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 9),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Ramazan Bayramı Arifesi" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 10),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Ramazan Bayramı 1. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 11),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Ramazan Bayramı 2. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 12),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Ramazan Bayramı 3. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 4, 23),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 1),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 15),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Kurban Bayramı Arifesi" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 16),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Kurban Bayramı 1. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 17),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Kurban Bayramı 2. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 18),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { true, "Kurban Bayramı 3. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 19),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 7, 15),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 8, 30),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 10, 28),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 10, 29),
                column: "is_provisional",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_provisional",
                table: "public_holidays");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 9),
                column: "name",
                value: "Ramazan Bayramı Arifesi (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 10),
                column: "name",
                value: "Ramazan Bayramı 1. Gün (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 11),
                column: "name",
                value: "Ramazan Bayramı 2. Gün (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 12),
                column: "name",
                value: "Ramazan Bayramı 3. Gün (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 15),
                column: "name",
                value: "Kurban Bayramı Arifesi (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 16),
                column: "name",
                value: "Kurban Bayramı 1. Gün (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 17),
                column: "name",
                value: "Kurban Bayramı 2. Gün (kesinleşmedi)");

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 18),
                column: "name",
                value: "Kurban Bayramı 3. Gün (kesinleşmedi)");
        }
    }
}
