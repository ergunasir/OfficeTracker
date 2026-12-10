using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfficeTracker.Domain;

namespace OfficeTracker.Infrastructure.Persistence.Configurations;

internal sealed class TrackerSettingsConfiguration : IEntityTypeConfiguration<TrackerSettings>
{
    public void Configure(EntityTypeBuilder<TrackerSettings> builder)
    {
        builder.ToTable("settings", t => t.HasCheckConstraint("ck_settings_singleton", "id = 1"));
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(s => s.OfficeRatio).HasColumnName("office_ratio").HasPrecision(4, 3);
        builder.Property(s => s.RoundingTolerance).HasColumnName("rounding_tolerance").HasPrecision(4, 3);
        builder.Property(s => s.ExcludeAnnualLeaveFromBase).HasColumnName("exclude_annual_leave_from_base");
        builder.Property(s => s.ExcludeSickLeaveFromBase).HasColumnName("exclude_sick_leave_from_base");
        builder.Property(s => s.TrackingStartDate).HasColumnName("tracking_start_date");

        // No seed row: ReferenceData creates it at startup only when it is missing, so a changed
        // default in code never overwrites saved settings.
    }
}
