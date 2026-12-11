using OfficeTracker.Application.Holidays;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

/// <summary>
/// Guards the built-in holiday catalog, which is copied from the official Diyanet "Resmi Tatiller" pages.
/// </summary>
public sealed class HolidayCatalogTests
{
    private static readonly IReadOnlyList<CatalogHoliday> Seed = HolidayCatalog.Entries;

    [Fact]
    public void Covers2026To2035WithOfficialDatesOnly()
    {
        Assert.Equal(Enumerable.Range(2026, 10), Seed.Select(h => h.Date.Year).Distinct().Order());
        Assert.Equal(171, Seed.Count);
        Assert.Equal(Seed.Count, Seed.Select(h => h.Date).Distinct().Count());
        Assert.Equal(Seed.OrderBy(h => h.Date), Seed);
        Assert.All(Seed, h => Assert.InRange(h.Name.Turkish.Length, 1, 100));
    }

    [Fact]
    public void EveryEntryHasANameInEveryLanguage()
    {
        Assert.All(Seed, h =>
        {
            var names = h.ToHoliday().Names;
            Assert.Equal(Languages.Supported.Order(), names.Select(n => n.Language).Order());
            Assert.All(names, n => Assert.InRange(n.Name.Trim().Length, 1, 100));
        });
        Assert.Equal("Ramadan Feast, Day 1", Find(2027, 3, 9)?.Name.English);
    }

    [Fact]
    public void Ramadan2027FollowsDiyanet()
    {
        Assert.True(Find(2027, 3, 8) is { IsHalfDay: true, Name.Turkish: "Ramazan Bayramı Arifesi" });
        Assert.True(Find(2027, 3, 9) is { IsHalfDay: false, Name.Turkish: "Ramazan Bayramı 1. Gün" });
        Assert.True(Find(2027, 3, 11) is { IsHalfDay: false, Name.Turkish: "Ramazan Bayramı 3. Gün" });
        Assert.Null(Find(2027, 3, 12));
    }

    [Fact]
    public void EveryFeastStartsAfterAnEve()
    {
        var firstDays = Seed.Where(h => h.Name.Turkish.Contains("Bayramı 1. Gün", StringComparison.Ordinal)).ToList();

        // Each year has one Kurban and at least one Ramazan feast (2033 has two).
        Assert.Equal(21, firstDays.Count);
        Assert.All(firstDays, h => Assert.Contains("Arifesi", Find(h.Date.AddDays(-1))?.Name.Turkish ?? string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public void CoincidingDaysAreMergedIntoOneFullDay()
    {
        Assert.True(Find(2029, 4, 23) is { IsHalfDay: false, Name.Turkish: "Ulusal Egemenlik ve Çocuk Bayramı / Kurban Bayramı Arifesi" });
        Assert.True(Find(2033, 1, 1) is { IsHalfDay: false, Name.English: "New Year's Day / Ramadan Feast Eve", Name.Turkish: "Yılbaşı / Ramazan Bayramı Arifesi" });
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

    private static CatalogHoliday? Find(int year, int month, int day) => Find(new DateOnly(year, month, day));

    private static CatalogHoliday? Find(DateOnly date) => Seed.SingleOrDefault(h => h.Date == date);
}
