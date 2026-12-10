using OfficeTracker.Application.Calendar;
using OfficeTracker.Application.Planning;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class PlanSuggesterTests
{
    private static readonly DateOnly December9 = new(2026, 12, 9);

    private static readonly PublicHoliday[] January2027Holidays =
    [
        new() { Date = new(2027, 1, 1), Name = "Yılbaşı" },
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
    public void SkipsTodayLeaveHalfDaysAndUsesFridaysLast()
    {
        // Week of 28 December: Mon leave, Tue half-day eve, so Wed and Thu come before Fri.
        DayEntry[] entries =
        [
            Office(new(2026, 12, 1)), Office(new(2026, 12, 2)),
            Office(new(2026, 12, 14)), Office(new(2026, 12, 15)),
            Office(new(2026, 12, 21)), Office(new(2026, 12, 22)),
            new() { Date = new(2026, 12, 28), Status = DayStatus.AnnualLeave },
        ];
        PublicHoliday[] holidays = [new() { Date = new(2026, 12, 29), Name = "Test Arifesi", IsHalfDay = true }];

        var picks = Suggest(2026, 12, entries, holidays, new(2026, 12, 7));

        Assert.DoesNotContain(new DateOnly(2026, 12, 7), picks);
        Assert.DoesNotContain(new DateOnly(2026, 12, 28), picks);
        Assert.DoesNotContain(new DateOnly(2026, 12, 29), picks);
        Assert.Contains(new DateOnly(2026, 12, 30), picks);
    }

    [Fact]
    public void NotEnoughFreeDays_SuggestsEveryFreeDay()
    {
        var picks = Suggest(2026, 12, [], [], new(2026, 12, 28));

        Assert.Equal([new(2026, 12, 29), new(2026, 12, 30), new(2026, 12, 31)], picks);
    }

    private static IReadOnlyList<DateOnly> Suggest(
        int year, int month, DayEntry[] entries, PublicHoliday[] holidays, DateOnly today) =>
        PlanSuggester.Suggest(MonthViewBuilder.Build(year, month, entries, holidays, new TrackerSettings(), today));

    private static DayEntry Office(DateOnly date) => new() { Date = date, Status = DayStatus.Office };
}
