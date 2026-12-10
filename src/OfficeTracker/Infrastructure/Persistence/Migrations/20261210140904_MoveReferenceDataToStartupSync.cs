using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfficeTracker.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Moves the official holidays and the settings row out of EF seed data; they are now synced at
    /// startup (ReferenceData). Edited by hand: removing HasData scaffolds a DeleteData for every
    /// seeded row, which would wipe the holidays and the user's settings, so no data is deleted here.
    /// The existing holidays are exactly the old seed, so they are marked as catalog rows.
    /// </summary>
    public partial class MoveReferenceDataToStartupSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_hidden",
                table: "public_holidays",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "source",
                table: "public_holidays",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Catalog");

            // The default only fills the existing rows; the app always writes the column itself.
            migrationBuilder.Sql("ALTER TABLE public_holidays ALTER COLUMN source DROP DEFAULT;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_hidden",
                table: "public_holidays");

            migrationBuilder.DropColumn(
                name: "source",
                table: "public_holidays");
        }
    }
}
