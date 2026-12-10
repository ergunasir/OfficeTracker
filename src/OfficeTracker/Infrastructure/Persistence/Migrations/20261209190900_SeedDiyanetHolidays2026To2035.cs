using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OfficeTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedDiyanetHolidays2026To2035 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 12));

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 9),
                columns: new[] { "is_half_day", "is_provisional", "name" },
                values: new object[] { false, false, "Ramazan Bayramı 1. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 10),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { false, "Ramazan Bayramı 2. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 11),
                columns: new[] { "is_provisional", "name" },
                values: new object[] { false, "Ramazan Bayramı 3. Gün" });

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 15),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 16),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 17),
                column: "is_provisional",
                value: false);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 18),
                column: "is_provisional",
                value: false);

            migrationBuilder.InsertData(
                table: "public_holidays",
                columns: new[] { "date", "is_half_day", "is_provisional", "name" },
                values: new object[,]
                {
                    { new DateOnly(2027, 3, 8), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2028, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2028, 2, 25), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2028, 2, 26), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2028, 2, 27), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2028, 2, 28), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2028, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2028, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2028, 5, 4), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2028, 5, 5), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2028, 5, 6), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2028, 5, 7), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2028, 5, 8), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2028, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2028, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2028, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2028, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2028, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2029, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2029, 2, 13), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2029, 2, 14), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2029, 2, 15), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2029, 2, 16), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2029, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı / Kurban Bayramı Arifesi" },
                    { new DateOnly(2029, 4, 24), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2029, 4, 25), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2029, 4, 26), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2029, 4, 27), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2029, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2029, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2029, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2029, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2029, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2029, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2030, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2030, 2, 3), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2030, 2, 4), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2030, 2, 5), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2030, 2, 6), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2030, 4, 12), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2030, 4, 13), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2030, 4, 14), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2030, 4, 15), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2030, 4, 16), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2030, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2030, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2030, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2030, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2030, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2030, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2030, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2031, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2031, 1, 23), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2031, 1, 24), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2031, 1, 25), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2031, 1, 26), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2031, 4, 1), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2031, 4, 2), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2031, 4, 3), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2031, 4, 4), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2031, 4, 5), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2031, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2031, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2031, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2031, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2031, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2031, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2031, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2032, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2032, 1, 13), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2032, 1, 14), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2032, 1, 15), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2032, 1, 16), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2032, 3, 21), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2032, 3, 22), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2032, 3, 23), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2032, 3, 24), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2032, 3, 25), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2032, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2032, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2032, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2032, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2032, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2032, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2032, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2033, 1, 1), false, false, "Yılbaşı / Ramazan Bayramı Arifesi" },
                    { new DateOnly(2033, 1, 2), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2033, 1, 3), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2033, 1, 4), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2033, 3, 10), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2033, 3, 11), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2033, 3, 12), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2033, 3, 13), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2033, 3, 14), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2033, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2033, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2033, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2033, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2033, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2033, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2033, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2033, 12, 22), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2033, 12, 23), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2033, 12, 24), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2033, 12, 25), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2034, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2034, 2, 28), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2034, 3, 1), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2034, 3, 2), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2034, 3, 3), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2034, 3, 4), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2034, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2034, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2034, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2034, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2034, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2034, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2034, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2034, 12, 11), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2034, 12, 12), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2034, 12, 13), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2034, 12, 14), false, false, "Ramazan Bayramı 3. Gün" },
                    { new DateOnly(2035, 1, 1), false, false, "Yılbaşı" },
                    { new DateOnly(2035, 2, 17), true, false, "Kurban Bayramı Arifesi" },
                    { new DateOnly(2035, 2, 18), false, false, "Kurban Bayramı 1. Gün" },
                    { new DateOnly(2035, 2, 19), false, false, "Kurban Bayramı 2. Gün" },
                    { new DateOnly(2035, 2, 20), false, false, "Kurban Bayramı 3. Gün" },
                    { new DateOnly(2035, 2, 21), false, false, "Kurban Bayramı 4. Gün" },
                    { new DateOnly(2035, 4, 23), false, false, "Ulusal Egemenlik ve Çocuk Bayramı" },
                    { new DateOnly(2035, 5, 1), false, false, "Emek ve Dayanışma Günü" },
                    { new DateOnly(2035, 5, 19), false, false, "Atatürk'ü Anma, Gençlik ve Spor Bayramı" },
                    { new DateOnly(2035, 7, 15), false, false, "Demokrasi ve Milli Birlik Günü" },
                    { new DateOnly(2035, 8, 30), false, false, "Zafer Bayramı" },
                    { new DateOnly(2035, 10, 28), true, false, "Cumhuriyet Bayramı Arifesi" },
                    { new DateOnly(2035, 10, 29), false, false, "Cumhuriyet Bayramı" },
                    { new DateOnly(2035, 11, 30), true, false, "Ramazan Bayramı Arifesi" },
                    { new DateOnly(2035, 12, 1), false, false, "Ramazan Bayramı 1. Gün" },
                    { new DateOnly(2035, 12, 2), false, false, "Ramazan Bayramı 2. Gün" },
                    { new DateOnly(2035, 12, 3), false, false, "Ramazan Bayramı 3. Gün" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 8));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 2, 25));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 2, 26));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 2, 27));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 2, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 4));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 5));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 6));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 7));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 8));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2028, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 2, 13));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 2, 14));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 2, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 2, 16));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 4, 24));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 4, 25));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 4, 26));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 4, 27));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2029, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 2, 3));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 2, 4));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 2, 5));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 2, 6));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 4, 12));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 4, 13));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 4, 14));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 4, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 4, 16));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2030, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 1, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 1, 24));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 1, 25));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 1, 26));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 4, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 4, 2));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 4, 3));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 4, 4));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 4, 5));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2031, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 1, 13));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 1, 14));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 1, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 1, 16));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 3, 21));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 3, 22));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 3, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 3, 24));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 3, 25));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2032, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 1, 2));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 1, 3));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 1, 4));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 3, 10));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 3, 11));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 3, 12));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 3, 13));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 3, 14));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 12, 22));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 12, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 12, 24));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2033, 12, 25));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 2, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 3, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 3, 2));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 3, 3));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 3, 4));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 12, 11));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 12, 12));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 12, 13));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2034, 12, 14));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 1, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 2, 17));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 2, 18));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 2, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 2, 20));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 2, 21));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 4, 23));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 5, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 5, 19));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 7, 15));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 8, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 10, 28));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 10, 29));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 11, 30));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 12, 1));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 12, 2));

            migrationBuilder.DeleteData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2035, 12, 3));

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 3, 9),
                columns: new[] { "is_half_day", "is_provisional", "name" },
                values: new object[] { true, true, "Ramazan Bayramı Arifesi" });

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
                keyValue: new DateOnly(2027, 5, 15),
                column: "is_provisional",
                value: true);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 16),
                column: "is_provisional",
                value: true);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 17),
                column: "is_provisional",
                value: true);

            migrationBuilder.UpdateData(
                table: "public_holidays",
                keyColumn: "date",
                keyValue: new DateOnly(2027, 5, 18),
                column: "is_provisional",
                value: true);

            migrationBuilder.InsertData(
                table: "public_holidays",
                columns: new[] { "date", "is_half_day", "is_provisional", "name" },
                values: new object[] { new DateOnly(2027, 3, 12), false, true, "Ramazan Bayramı 3. Gün" });
        }
    }
}
