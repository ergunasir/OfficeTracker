using OfficeTracker.Application.Summaries;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class YearlySummaryCalculatorTests
{
    private static readonly DateOnly December9 = new(2026, 12, 9);

    [Fact]
    public void Year2026_OnlyNovemberAndDecemberAreTracked()
    {
        var year = YearlySummaryCalculator.Calculate(2026, [], [], new TrackerSettings(), December9);

        Assert.Equal(12, year.Months.Count);
        Assert.All(year.Months.Take(10), m => Assert.Equal(MonthProgress.NotTracked, m.Progress));
        Assert.True(year.IsTracked);
        Assert.Equal(4 + 8, year.Target);
    }

    [Fact]
    public void Year2026_SumsAttendedAndPlannedAcrossMonths()
    {
        DayEntry[] entries =
        [
            Office(new(2026, 11, 30)),
            Office(new(2026, 12, 1)),
            Office(new(2026, 12, 8)),
            Office(new(2026, 12, 14)),
            Office(new(2026, 12, 15)),
        ];

        var year = YearlySummaryCalculator.Calculate(2026, entries, [], new TrackerSettings(), December9);

        Assert.Equal(3, year.AttendedDays);
        Assert.Equal(2, year.PlannedDays);
        Assert.Equal(0.25m, year.AttendedRatio);
        Assert.Equal(MonthProgress.Missed, year.Months[10].Progress);
        Assert.Equal(MonthProgress.Open, year.Months[11].Progress);
        Assert.Equal(0, year.AchievedMonths);
    }

    [Fact]
    public void MonthWithTargetMet_IsAchievedEvenBeforeItEnds()
    {
        var november = Enumerable.Range(16, 15)
            .Select(d => new DateOnly(2026, 11, d))
            .Where(d => d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            .Take(4)
            .Select(Office)
            .ToArray();

        var year = YearlySummaryCalculator.Calculate(2026, november, [], new TrackerSettings(), new(2026, 11, 20));

        Assert.Equal(MonthProgress.Achieved, year.Months[10].Progress);
        Assert.Equal(1, year.AchievedMonths);
    }

    [Fact]
    public void YearBeforeTrackingStart_IsNotTracked()
    {
        var year = YearlySummaryCalculator.Calculate(2025, [], [], new TrackerSettings(), December9);

        Assert.False(year.IsTracked);
        Assert.Equal(0, year.Target);
        Assert.Equal(0m, year.AttendedRatio);
    }

    private static DayEntry Office(DateOnly date) => new() { Date = date, Status = DayStatus.Office };
}
