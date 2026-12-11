using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfficeTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDayEntryNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "note",
                table: "day_entries");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "note",
                table: "day_entries",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
