using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using OfficeTracker.Domain;
using OfficeTracker.Infrastructure.Persistence;

namespace OfficeTracker.Tests;

/// <summary>
/// Guards the seeded holiday list, which is copied from the official Diyanet "Resmi Tatiller" pages.
/// </summary>
public sealed class HolidaySeedTests
{
    private static readonly IReadOnlyList<PublicHoliday> Seed = LoadSeed();

    [Fact]
    public void Covers2026To2035WithOfficialDatesOnly()
    {
        Assert.Equal(Enumerable.Range(2026, 10), Seed.Select(h => h.Date.Year).Distinct().Order());
        Assert.DoesNotContain(Seed, h => h.IsProvisional);
        Assert.All(Seed, h => Assert.InRange(h.Name.Length, 1, 100));
    }

    [Fact]
    public void Ramadan2027FollowsDiyanet()
    {
        Assert.True(Find(2027, 3, 8) is { IsHalfDay: true, Name: "Ramazan Bayramı Arifesi" });
        Assert.True(Find(2027, 3, 9) is { IsHalfDay: false, Name: "Ramazan Bayramı 1. Gün" });
        Assert.True(Find(2027, 3, 11) is { IsHalfDay: false, Name: "Ramazan Bayramı 3. Gün" });
        Assert.Null(Find(2027, 3, 12));
    }

    [Fact]
    public void EveryFeastStartsAfterAnEve()
    {
        var firstDays = Seed.Where(h => h.Name.Contains("Bayramı 1. Gün", StringComparison.Ordinal)).ToList();

        // Each year has one Kurban and at least one Ramazan feast (2033 has two).
        Assert.Equal(21, firstDays.Count);
        Assert.All(firstDays, h => Assert.Contains("Arifesi", Find(h.Date.AddDays(-1))?.Name ?? string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public void CoincidingDaysAreMergedIntoOneFullDay()
    {
        Assert.True(Find(2029, 4, 23) is { IsHalfDay: false, Name: "Ulusal Egemenlik ve Çocuk Bayramı / Kurban Bayramı Arifesi" });
        Assert.True(Find(2033, 1, 1) is { IsHalfDay: false, Name: "Yılbaşı / Ramazan Bayramı Arifesi" });
    }

    [Fact]
    public void RepublicDayEveIsHalfDayEveryYear()
    {
        Assert.All(Enumerable.Range(2026, 10), year =>
        {
            Assert.True(Find(year, 10, 28) is { IsHalfDay: true });
            Assert.True(Find(year, 10, 29) is { IsHalfDay: false });
        });
    }

    private static PublicHoliday? Find(int year, int month, int day) => Find(new DateOnly(year, month, day));

    private static PublicHoliday? Find(DateOnly date) => Seed.SingleOrDefault(h => h.Date == date);

    private static List<PublicHoliday> LoadSeed()
    {
        // Building the model needs no database connection.
        var options = new DbContextOptionsBuilder<OfficeTrackerDbContext>().UseNpgsql("Host=unused").Options;
        using var context = new OfficeTrackerDbContext(options);
        var rows = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(PublicHoliday))!.GetSeedData();
        return rows.Select(ToHoliday).ToList();
    }

    private static PublicHoliday ToHoliday(IDictionary<string, object?> row) => new()
    {
        Date = (DateOnly)row[nameof(PublicHoliday.Date)]!,
        Name = (string)row[nameof(PublicHoliday.Name)]!,
        IsHalfDay = row.TryGetValue(nameof(PublicHoliday.IsHalfDay), out var half) && half is true,
        IsProvisional = row.TryGetValue(nameof(PublicHoliday.IsProvisional), out var provisional) && provisional is true,
    };
}
