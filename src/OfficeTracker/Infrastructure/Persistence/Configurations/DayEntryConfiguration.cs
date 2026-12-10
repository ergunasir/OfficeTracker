using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfficeTracker.Domain;

namespace OfficeTracker.Infrastructure.Persistence.Configurations;

internal sealed class DayEntryConfiguration : IEntityTypeConfiguration<DayEntry>
{
    public void Configure(EntityTypeBuilder<DayEntry> builder)
    {
        builder.ToTable("day_entries");
        builder.HasKey(e => e.Date);
        builder.Property(e => e.Date).HasColumnName("date");
        builder.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16);
        builder.Property(e => e.Note).HasColumnName("note").HasMaxLength(200);
    }
}
