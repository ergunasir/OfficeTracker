using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfficeTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHolidayNamesPerLanguage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "public_holiday_names",
                columns: table => new
                {
                    language = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    holiday_date = table.Column<DateOnly>(type: "date", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_public_holiday_names", x => new { x.holiday_date, x.language });
                    table.ForeignKey(
                        name: "FK_public_holiday_names_public_holidays_holiday_date",
                        column: x => x.holiday_date,
                        principalTable: "public_holidays",
                        principalColumn: "date",
                        onDelete: ReferentialAction.Cascade);
                });

            // Every name stored so far is Turkish: the catalog was Turkish-only and so was the UI used to
            // enter holidays. The startup catalog sync then adds the English names of catalog rows.
            migrationBuilder.Sql(
                """
                INSERT INTO public_holiday_names (holiday_date, language, name)
                SELECT date, 'tr', name FROM public_holidays;
                """);

            migrationBuilder.DropColumn(
                name: "name",
                table: "public_holidays");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "public_holidays",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            // Keeps the Turkish name, else the English one, else any.
            migrationBuilder.Sql(
                """
                UPDATE public_holidays h
                SET name = (
                    SELECT n.name FROM public_holiday_names n
                    WHERE n.holiday_date = h.date
                    ORDER BY CASE n.language WHEN 'tr' THEN 0 WHEN 'en' THEN 1 ELSE 2 END, n.language
                    LIMIT 1)
                WHERE EXISTS (SELECT 1 FROM public_holiday_names n WHERE n.holiday_date = h.date);
                """);

            migrationBuilder.DropTable(
                name: "public_holiday_names");
        }
    }
}
