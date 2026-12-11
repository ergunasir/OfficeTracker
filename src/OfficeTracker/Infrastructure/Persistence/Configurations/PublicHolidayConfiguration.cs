using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfficeTracker.Domain;

namespace OfficeTracker.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps holidays. The official list is not seeded here: it lives in
/// <see cref="Application.Holidays.HolidayCatalog"/> and is synced at startup, so catalog updates never
/// override the user's changes.
/// </summary>
internal sealed class PublicHolidayConfiguration : IEntityTypeConfiguration<PublicHoliday>
{
    public void Configure(EntityTypeBuilder<PublicHoliday> builder)
    {
        builder.ToTable("public_holidays");
        builder.HasKey(h => h.Date);
        builder.Property(h => h.Date).HasColumnName("date");
        builder.Property(h => h.IsHalfDay).HasColumnName("is_half_day");
        builder.Property(h => h.IsProvisional).HasColumnName("is_provisional");
        builder.Property(h => h.Source).HasColumnName("source").HasConversion<string>().HasMaxLength(16);
        builder.Property(h => h.IsHidden).HasColumnName("is_hidden");

        // One row per language; deleting a holiday deletes its names.
        builder.OwnsMany(h => h.Names, names =>
        {
            names.ToTable("public_holiday_names");
            names.WithOwner().HasForeignKey("HolidayDate");
            names.Property<DateOnly>("HolidayDate").HasColumnName("holiday_date");
            names.Property(n => n.Language).HasColumnName("language").HasMaxLength(16);
            names.Property(n => n.Name).HasColumnName("name").HasMaxLength(100);
            names.HasKey("HolidayDate", nameof(HolidayName.Language));
        });
    }
}
