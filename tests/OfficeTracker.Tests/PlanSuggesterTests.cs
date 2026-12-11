using OfficeTracker.Application.Calendar;
using OfficeTracker.Application.Planning;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class PlanSuggesterTests
{
    private static readonly DateOnly December9 = new(2026, 12, 9);

    private static readonly PublicHoliday[] January2027Holidays =
    [
        new() { Date = new(2027, 1, 1), Names = [new("tr", "Yılbaşı")] },
    ];

    [Fact]
    public void January2027_SpreadsSevenDaysTwoTwoTwoOne()
    {
        var picks = Suggest(2027, 1, [], January2027Holidays, December9);

        Assert.Equal(
            [
                new(2027, 1, 4), new(2027, 1, 5),
                new(2027, 1, 11), new(2027, 1, 12),
                new(2027, 1, 18), new(2027, 1, 19),
                new(2027, 1, 25),
            ],
            picks);
    }

    [Fact]
    public void December2026_AlreadyPlanned_SuggestsNothing()
    {
        DayEntry[] entries =
        [
            Office(new(2026, 12, 1)), Office(new(2026, 12, 8)),
            Office(new(2026, 12, 14)), Office(new(2026, 12, 15)),
            Office(new(2026, 12, 21)), Office(new(2026, 12, 22)),
            Office(new(2026, 12, 28)), Office(new(2026, 12, 29)),
        ];

        Assert.Empty(Suggest(2026, 12, entries, [], December9));
    }

    [Fact]
    public void WeeksWithOfficeDaysAlready_AreFilledLast()
    {
        // Two days in the week of 14 December are planned, so the other weeks get picks first.
        DayEntry[] entries = [Office(new(2026, 12, 14)), Office(new(2026, 12, 15))];

        var picks = Suggest(2026, 12, entries, [], December9);

        Assert.Equal(6, picks.Count);
        Assert.DoesNotContain(picks, d => d.Day is >= 14 and <= 18);
        Assert.All(picks, d => Assert.True(d > December9));
    }

    [Fact]
    public void SkipsTodayAndLeave_ButSuggestsHalfDayEves()
    {
        // Target 8 (21.5 base days); 2 attended and 4 planned, so 2 more are needed. The week of
        // 7 December gets the first pick after today; the week of 28 December (Mon leave, Tue eve)
        // gets the eve, the earliest free day of that week.
        DayEntry[] entries =
        [
            Office(new(2026, 12, 1)), Office(new(2026, 12, 2)),
            Office(new(2026, 12, 14)), Office(new(2026, 12, 15)),
            Office(new(2026, 12, 21)), Office(new(2026, 12, 22)),
            new() { Date = new(2026, 12, 28), Status = DayStatus.AnnualLeave },
        ];
        PublicHoliday[] holidays = [new() { Date = new(2026, 12, 29), Names = [new("tr", "Test Arifesi")], IsHalfDay = true }];

        var picks = Suggest(2026, 12, entries, holidays, new(2026, 12, 7));

        Assert.Equal([new(2026, 12, 8), new(2026, 12, 29)], picks);
    }

    [Fact]
    public void FridaysComeLastWithinAWeek()
    {
        // Only the week of 21 December is tracked and free; 80% of 5 days needs 4 picks.
        DayEntry[] leave = [.. Enumerable.Range(28, 4).Select(day => new DayEntry { Date = new(2026, 12, day), Status = DayStatus.AnnualLeave })];
        var settings = new TrackerSettings { TrackingStartDate = new(2026, 12, 21), OfficeRatio = 0.8m };

        var view = MonthViewBuilder.Build(2026, 12, leave, [], settings, new(2026, 12, 18));

        Assert.Equal([new(2026, 12, 21), new(2026, 12, 22), new(2026, 12, 23), new(2026, 12, 24)], PlanSuggester.Suggest(view));
    }

    [Theory]
    [InlineData(2026, 10, 2026, 10, 5)]
    [InlineData(2026, 10, 2026, 10, 27)]
    [InlineData(2026, 11, 2026, 11, 2)]
    [InlineData(2026, 12, 2026, 12, 7)]
    [InlineData(2027, 3, 2027, 3, 1)]
    public void AvailableDays_MatchTheSuggestionCandidates(int year, int month, int todayYear, int todayMonth, int todayDay)
    {
        PublicHoliday[] holidays =
        [
            new() { Date = new(2026, 10, 28), Names = [new("tr", "Cumhuriyet Bayramı Arifesi")], IsHalfDay = true },
            new() { Date = new(2026, 10, 29), Names = [new("tr", "Cumhuriyet Bayramı")] },
            new() { Date = new(2027, 3, 8), Names = [new("tr", "Ramazan Bayramı Arifesi")], IsHalfDay = true },
            new() { Date = new(2027, 3, 9), Names = [new("tr", "Ramazan Bayramı 1. Gün")] },
        ];
        DayEntry[] entries = [new() { Date = new(2026, 12, 10), Status = DayStatus.SickLeave }, Office(new(2026, 12, 11))];
        var settings = new TrackerSettings { TrackingStartDate = new(2026, 10, 1) };

        var view = MonthViewBuilder.Build(year, month, entries, holidays, settings, new DateOnly(todayYear, todayMonth, todayDay));

        Assert.Equal(view.Summary.AvailableDays, view.Weeks.SelectMany(w => w.Days).Count(PlanSuggester.IsCandidate));
    }

    [Fact]
    public void NotEnoughFreeDays_SuggestsEveryFreeDay()
    {
        var picks = Suggest(2026, 12, [], [], new(2026, 12, 28));

        Assert.Equal([new(2026, 12, 29), new(2026, 12, 30), new(2026, 12, 31)], picks);
    }

    private static IReadOnlyList<DateOnly> Suggest(
        int year, int month, DayEntry[] entries, PublicHoliday[] holidays, DateOnly today) =>
        PlanSuggester.Suggest(MonthViewBuilder.Build(year, month, entries, holidays, TestSettings.Create(), today));

    private static DayEntry Office(DateOnly date) => new() { Date = date, Status = DayStatus.Office };
}
