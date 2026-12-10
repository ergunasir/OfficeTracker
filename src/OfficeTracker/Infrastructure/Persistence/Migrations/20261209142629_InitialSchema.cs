using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OfficeTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "day_entries",
                columns: table => new
                {
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    note = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_day_entries", x => x.date);
                });

            migrationBuilder.CreateTable(
                name: "public_holidays",
                columns: table => new
                {
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_half_day = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_public_holidays", x => x.date);
                });

            migrationBuilder.CreateTable(
                name: "settings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    office_ratio = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: false),
                    rounding_tolerance = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: false),
                    exclude_annual_leave_from_base = table.Column<bool>(type: "boolean", nullable: false),
                    exclude_sick_leave_from_base = table.Column<bool>(type: "boolean", nullable: false),
                    tracking_start_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_settings", x => x.id);
                    table.CheckConstraint("ck_settings_singleton", "id = 1");
                });

            migrationBuilder.InsertData(
                table: "public_holidays",
                columns: new[] { "date", "is_half_day", "name" },
                values: new object[,]
                {
                    { new DateOnly(2026, 1, 1), false, "Yılbaşı" },
                    { new DateOnly(2026, 3, 19), true, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2026, 3, 20), false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2026, 3, 21), false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2026, 3, 22), false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2026, 4, 23), false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2026, 5, 1), false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2026, 5, 19), false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2026, 5, 26), true, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2026, 5, 27), false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2026, 5, 28), false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2026, 5, 29), false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2026, 5, 30), false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2026, 7, 15), false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2026, 8, 30), false, "Zafer Bayramı" },
                    { new DateOnly(2026, 10, 28), true, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2026, 10, 29), false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2027, 1, 1), false, "Yılbaşı" },
                    { new DateOnly(2027, 3, 9), true, "Ramazan Bayramı Arifesi (kesinleşmedi)" },
                    { new DateOnly(2027, 3, 10), false, "Ramazan Bayramı 1. Gün (kesinleşmedi)" },
                    { new DateOnly(2027, 3, 11), false, "Ramazan Bayramı 2. Gün (kesinleşmedi)" },
                    { new DateOnly(2027, 3, 12), false, "Ramazan Bayramı 3. Gün (kesinleşmedi)" },
                    { new DateOnly(2027, 4, 23), false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2027, 5, 1), false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2027, 5, 15), true, "Kurban Bayramı Arifesi (kesinleşmedi)" },
                    { new DateOnly(2027, 5, 16), false, "Kurban Bayramı 1. Gün (kesinleşmedi)" },
                    { new DateOnly(2027, 5, 17), false, "Kurban Bayramı 2. Gün (kesinleşmedi)" },
                    { new DateOnly(2027, 5, 18), false, "Kurban Bayramı 3. Gün (kesinleşmedi)" },
                    { new DateOnly(2027, 5, 19), false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı / Kurban Bayramı 4. Gün" },
                    { new DateOnly(2027, 7, 15), false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2027, 8, 30), false, "Zafer Bayramı" },
                    { new DateOnly(2027, 10, 28), true, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2027, 10, 29), false, "Cumhuriyet Bayramı" }
                });

            migrationBuilder.InsertData(
                table: "settings",
                columns: new[] { "id", "exclude_annual_leave_from_base", "exclude_sick_leave_from_base", "office_ratio", "rounding_tolerance", "tracking_start_date" },
                values: new object[] { 1, true, true, 0.35m, 0.1m, new DateOnly(2026, 11, 16) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "day_entries");

            migrationBuilder.DropTable(
                name: "public_holidays");

            migrationBuilder.DropTable(
                name: "settings");
        }
    }
}
