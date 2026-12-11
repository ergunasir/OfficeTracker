using OfficeTracker.Application.Summaries;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class MonthlySummaryCalculatorTests
{
    private static readonly DateOnly December9 = new(2026, 12, 9);

    private static readonly PublicHoliday[] OctoberHolidays =
    [
        new() { Date = new(2026, 10, 28), Names = [new("tr", "Cumhuriyet Bayramı Arifesi")], IsHalfDay = true },
        new() { Date = new(2026, 10, 29), Names = [new("tr", "Cumhuriyet Bayramı")] },
    ];

    [Fact]
    public void December2026_NoEntries_TargetIsEightOfTwentyThree()
    {
        var summary = Calculate(2026, 12, [], today: December9);

        Assert.True(summary.IsTracked);
        Assert.Equal(23m, summary.WorkingDays);
        Assert.Equal(23m, summary.BaseDays);
        Assert.Equal(8.05m, summary.ExactTarget);
        Assert.Equal(8, summary.Target);
        Assert.Equal(8, summary.RemainingDays);
        Assert.Equal(16, summary.AvailableDays);
        Assert.Equal(SummaryStatus.NeedsPlanning, summary.Status);
    }

    [Fact]
    public void December2026_TwoAttendedSixPlanned_SixToAttendNoneLeftToPlan()
    {
        var summary = Calculate(2026, 12, DecemberOfficeDays(1, 8, 14, 15, 21, 22, 28, 29), today: new(2026, 12, 10));

        Assert.Equal(8, summary.Target);
        Assert.Equal(2, summary.AttendedDays);
        Assert.Equal(6, summary.DaysToAttend);
        Assert.Equal(6, summary.PlannedDays);
        Assert.Equal(0, summary.RemainingDays);
        Assert.Equal(SummaryStatus.OnTrack, summary.Status);
    }

    [Fact]
    public void DaysToAttend_IsZeroOnceTheTargetIsMet()
    {
        var summary = Calculate(2026, 12, DecemberOfficeDays(1, 2, 3, 4, 7, 8, 9, 10, 11), today: new(2026, 12, 11));

        Assert.Equal(9, summary.AttendedDays);
        Assert.Equal(0, summary.DaysToAttend);
    }

    [Fact]
    public void December2026_FiveDaysAnnualLeave_TargetIsSevenOfEighteen()
    {
        var summary = Calculate(2026, 12, Range(new(2026, 12, 21), new(2026, 12, 25), DayStatus.AnnualLeave), today: December9);

        Assert.Equal(5m, summary.AnnualLeaveDays);
        Assert.Equal(18m, summary.BaseDays);
        Assert.Equal(6.3m, summary.ExactTarget);
        Assert.Equal(7, summary.Target);
        Assert.Equal(11, summary.AvailableDays);
    }

    [Fact]
    public void November2026_CountsOnlyFromTrackingStart()
    {
        var summary = Calculate(2026, 11, [Entry(new(2026, 11, 30), DayStatus.Office)], today: December9);

        Assert.Equal(11m, summary.WorkingDays);
        Assert.Equal(3.85m, summary.ExactTarget);
        Assert.Equal(4, summary.Target);
        Assert.Equal(1, summary.AttendedDays);
        Assert.Equal(SummaryStatus.Unreachable, summary.Status);
    }

    [Fact]
    public void OfficeDayInPreviousMonth_IsNotCountedInThisMonth()
    {
        DayEntry[] entries = [Entry(new(2026, 11, 30), DayStatus.Office), Entry(new(2026, 12, 1), DayStatus.Office)];

        var summary = Calculate(2026, 12, entries, today: December9);

        Assert.Equal(1, summary.AttendedDays);
        Assert.Equal(7, summary.RemainingDays);
    }

    [Fact]
    public void OfficeDays_TodayCountsAsAttended_LaterDaysAsPlanned()
    {
        DayEntry[] entries =
        [
            Entry(new(2026, 12, 1), DayStatus.Office),
            Entry(December9, DayStatus.Office),
            Entry(new(2026, 12, 15), DayStatus.Office),
        ];

        var summary = Calculate(2026, 12, entries, today: December9);

        Assert.Equal(2, summary.AttendedDays);
        Assert.Equal(1, summary.PlannedDays);
        Assert.Equal(5, summary.RemainingDays);
        Assert.Equal(15, summary.AvailableDays);
    }

    [Fact]
    public void TargetCoveredByPlannedDays_IsOnTrack()
    {
        var summary = Calculate(2026, 12, Range(new(2026, 12, 14), new(2026, 12, 23), DayStatus.Office), today: December9);

        Assert.Equal(8, summary.PlannedDays);
        Assert.Equal(0, summary.RemainingDays);
        Assert.Equal(SummaryStatus.OnTrack, summary.Status);
    }

    [Fact]
    public void TargetCoveredByAttendedDays_IsAchieved()
    {
        var summary = Calculate(2026, 12, Range(new(2026, 12, 1), new(2026, 12, 10), DayStatus.Office), today: new(2026, 12, 31));

        Assert.Equal(8, summary.AttendedDays);
        Assert.Equal(SummaryStatus.Achieved, summary.Status);
    }

    [Fact]
    public void HalfDayHoliday_CountsAsHalfWorkingDay()
    {
        var settings = new TrackerSettings { TrackingStartDate = new(2026, 1, 1) };

        var summary = Calculate(2026, 10, [Entry(new(2026, 10, 28), DayStatus.AnnualLeave)], new(2026, 11, 1), settings, OctoberHolidays);

        Assert.Equal(20.5m, summary.WorkingDays);
        Assert.Equal(0.5m, summary.AnnualLeaveDays);
        Assert.Equal(20m, summary.BaseDays);
        Assert.Equal(7, summary.Target);
    }

    [Fact]
    public void EntriesOnWeekendsAndFullHolidays_AreIgnored()
    {
        var settings = new TrackerSettings { TrackingStartDate = new(2026, 1, 1) };
        DayEntry[] entries = [Entry(new(2026, 10, 3), DayStatus.Office), Entry(new(2026, 10, 29), DayStatus.Office)];

        var summary = Calculate(2026, 10, entries, new(2026, 11, 1), settings, OctoberHolidays);

        Assert.Equal(0, summary.AttendedDays);
    }

    [Fact]
    public void SickLeave_KeptInBase_WhenSettingIsOff()
    {
        var settings = new TrackerSettings { ExcludeSickLeaveFromBase = false };

        var summary = Calculate(2026, 12, Range(new(2026, 12, 21), new(2026, 12, 25), DayStatus.SickLeave), December9, settings);

        Assert.Equal(5m, summary.SickLeaveDays);
        Assert.Equal(23m, summary.BaseDays);
        Assert.Equal(8, summary.Target);
    }

    [Fact]
    public void MonthBeforeTrackingStart_IsNotTracked()
    {
        var summary = Calculate(2026, 10, [], today: December9);

        Assert.False(summary.IsTracked);
        Assert.Equal(SummaryStatus.NotTracked, summary.Status);
    }

    [Fact]
    public void NotEnoughDaysLeft_IsUnreachable()
    {
        var summary = Calculate(2026, 12, [], today: new(2026, 12, 28));

        Assert.Equal(3, summary.AvailableDays);
        Assert.Equal(SummaryStatus.Unreachable, summary.Status);
    }

    private static MonthlySummary Calculate(
        int year,
        int month,
        IEnumerable<DayEntry> entries,
        DateOnly today,
        TrackerSettings? settings = null,
        IEnumerable<PublicHoliday>? holidays = null) =>
        MonthlySummaryCalculator.Calculate(year, month, entries, holidays ?? [], settings ?? TestSettings.Create(), today);

    private static DayEntry Entry(DateOnly date, DayStatus status) => new() { Date = date, Status = status };

    private static DayEntry[] DecemberOfficeDays(params int[] days) =>
        [.. days.Select(day => Entry(new(2026, 12, day), DayStatus.Office))];

    /// <summary>Creates entries for every weekday in the inclusive range.</summary>
    private static DayEntry[] Range(DateOnly first, DateOnly last, DayStatus status)
    {
        var entries = new List<DayEntry>();
        for (var day = first; day <= last; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                entries.Add(Entry(day, status));
            }
        }

        return [.. entries];
    }
}
