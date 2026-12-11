using System.Globalization;
using OfficeTracker.Application.Calendar;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class MonthViewBuilderTests
{
    private static readonly DateOnly December9 = new(2026, 12, 9);

    [Fact]
    public void December2026_HasFiveFullRowsFilledWithNeighbouringDays()
    {
        var view = MonthViewBuilder.Build(2026, 12, [], [], TestSettings.Create(), December9);
        var days = view.Weeks.SelectMany(w => w.Days).ToList();

        Assert.Equal(5, view.Weeks.Count);
        Assert.All(days, d => Assert.NotNull(d));
        Assert.Equal((new DateOnly(2026, 11, 30), false), (days[0]!.Date, days[0]!.IsInMonth));
        Assert.Equal((new DateOnly(2026, 12, 1), true), (days[1]!.Date, days[1]!.IsInMonth));
        Assert.Equal((new DateOnly(2026, 12, 31), true), (days[^2]!.Date, days[^2]!.IsInMonth));
        Assert.Equal((new DateOnly(2027, 1, 1), false), (days[^1]!.Date, days[^1]!.IsInMonth));
        Assert.Equal(23, days.Count(d => d!.IsInMonth));
    }

    [Theory]
    [InlineData(2026, 8, "2026-08-03", "2026-09-04")] // Starts on a Saturday, ends on a Monday.
    [InlineData(2027, 1, "2026-12-28", "2027-01-29")] // Ends on a Sunday.
    [InlineData(2000, 1, "2000-01-03", "2000-02-04")] // The supported years start on a Saturday …
    [InlineData(2100, 12, "2100-11-29", "2100-12-31")] // … and end on a Friday, so the grid never leaves them.
    public void GridRange_RunsFromTheFirstRowsMondayToTheLastRowsFriday(int year, int month, string first, string last) =>
        Assert.Equal((DateOnly.Parse(first, CultureInfo.InvariantCulture), DateOnly.Parse(last, CultureInfo.InvariantCulture)), MonthViewBuilder.GridRange(year, month));

    [Fact]
    public void NeighbouringDays_ShowTheirOwnDataButDoNotCountTowardsTheMonth()
    {
        DayEntry[] entries =
        [
            new() { Date = new(2026, 11, 30), Status = DayStatus.Office },
            new() { Date = new(2026, 12, 1), Status = DayStatus.Office },
        ];
        PublicHoliday[] holidays = [new() { Date = new(2027, 1, 1), Names = [new("en", "New Year's Day")] }];

        var view = MonthViewBuilder.Build(2026, 12, entries, holidays, TestSettings.Create(), December9);
        var days = Days(view);

        Assert.Equal(DayStatus.Office, days[new(2026, 11, 30)].Status);
        Assert.True(days[new(2026, 11, 30)].CanBeMarked);
        Assert.Equal(DayKind.Holiday, days[new(2027, 1, 1)].Kind);
        Assert.Equal(1, view.Weeks[0].OfficeDays);
        Assert.Equal(1, view.Summary.AttendedDays);
    }

    [Fact]
    public void December2026_RowsAreNumberedWithinMonthAndCarryIsoWeeks()
    {
        var view = MonthViewBuilder.Build(2026, 12, [], [], TestSettings.Create(), December9);

        Assert.Equal([1, 2, 3, 4, 5], view.Weeks.Select(w => w.Index));
        Assert.Equal([49, 50, 51, 52, 53], view.Weeks.Select(w => w.IsoWeek));
    }

    [Fact]
    public void January2027_FirstRowBelongsToLastIsoWeekOf2026()
    {
        var view = MonthViewBuilder.Build(2027, 1, [], [], TestSettings.Create(), December9);

        Assert.Equal((1, 53), (view.Weeks[0].Index, view.Weeks[0].IsoWeek));
        Assert.Equal((2, 1), (view.Weeks[1].Index, view.Weeks[1].IsoWeek));
    }

    [Theory]
    [InlineData(2026, 12, "2026-12-09", 2)] // A Wednesday.
    [InlineData(2026, 12, "2026-12-13", 2)] // A Sunday keeps the week just ending.
    [InlineData(2026, 12, "2026-12-14", 3)] // A Monday starts the next one.
    [InlineData(2027, 1, "2026-12-29", 1)] // Today's week shows in the next month's first row too.
    [InlineData(2026, 11, "2026-12-29", null)] // A month without today's week has no current row.
    public void CurrentWeek_IsTheRowTodayFallsIn(int year, int month, string today, int? expectedIndex)
    {
        var view = MonthViewBuilder.Build(year, month, [], [], TestSettings.Create(), DateOnly.Parse(today, CultureInfo.InvariantCulture));

        Assert.Equal(expectedIndex, view.Weeks.SingleOrDefault(w => w.IsCurrent)?.Index);
    }

    [Fact]
    public void Days_CarryStatusTodayAndPastFlags()
    {
        DayEntry[] entries =
        [
            new() { Date = new(2026, 12, 1), Status = DayStatus.Office },
            new() { Date = new(2026, 12, 3), Status = DayStatus.AnnualLeave },
        ];

        var view = MonthViewBuilder.Build(2026, 12, entries, [], TestSettings.Create(), December9);
        var days = view.Weeks.SelectMany(w => w.Days).OfType<CalendarDay>().ToDictionary(d => d.Date);

        Assert.Equal(DayStatus.Office, days[new(2026, 12, 1)].Status);
        Assert.True(days[new(2026, 12, 1)].IsPast);
        Assert.Equal(DayStatus.AnnualLeave, days[new(2026, 12, 3)].Status);
        Assert.True(days[December9].IsToday);
        Assert.Equal(DayStatus.Home, days[new(2026, 12, 10)].Status);
        Assert.Equal(1, view.Weeks[0].OfficeDays);
        Assert.Equal(1, view.Summary.AttendedDays);
    }

    [Fact]
    public void November2026_DaysBeforeTrackingStartAreUntracked()
    {
        var view = MonthViewBuilder.Build(2026, 11, [], [], TestSettings.Create(), December9);
        var days = view.Weeks.SelectMany(w => w.Days).OfType<CalendarDay>().Where(d => d.IsInMonth).ToList();

        Assert.Equal(new DateOnly(2026, 11, 2), view.Weeks[0].Days[0]!.Date);
        Assert.All(days.Where(d => d.Date.Day < 16), d => Assert.Equal(DayKind.Untracked, d.Kind));
        Assert.All(days.Where(d => d.Date.Day >= 16), d => Assert.Equal(DayKind.Workday, d.Kind));
        Assert.Equal(new DateOnly(2026, 11, 30), view.Weeks[^1].Days[0]!.Date);
    }

    [Fact]
    public void Holidays_AreFlaggedByKind()
    {
        PublicHoliday[] holidays =
        [
            new() { Date = new(2026, 10, 28), Names = [new("tr", "Cumhuriyet Bayramı Arifesi")], IsHalfDay = true },
            new() { Date = new(2026, 10, 29), Names = [new("tr", "Cumhuriyet Bayramı")] },
        ];
        var settings = new TrackerSettings { TrackingStartDate = new(2026, 1, 1) };

        var view = MonthViewBuilder.Build(2026, 10, [], holidays, settings, December9);
        var days = view.Weeks.SelectMany(w => w.Days).OfType<CalendarDay>().ToDictionary(d => d.Date);

        Assert.Equal(DayKind.HalfDayHoliday, days[new(2026, 10, 28)].Kind);
        Assert.True(days[new(2026, 10, 28)].CanBeMarked);
        Assert.Equal(DayKind.Holiday, days[new(2026, 10, 29)].Kind);
        Assert.False(days[new(2026, 10, 29)].CanBeMarked);
        Assert.Equal("Cumhuriyet Bayramı", Assert.Single(days[new(2026, 10, 29)].HolidayNames!).Name);
        Assert.Null(days[new(2026, 10, 30)].HolidayNames);
    }

    [Fact]
    public void Marks_OnFullHolidaysOrBeforeTrackingStart_AreKeptButShownAsHome()
    {
        DayEntry[] entries =
        [
            new() { Date = new(2026, 11, 2), Status = DayStatus.Office },
            new() { Date = new(2026, 12, 2), Status = DayStatus.Office },
            new() { Date = new(2026, 12, 3), Status = DayStatus.Office },
        ];
        PublicHoliday[] holidays = [new() { Date = new(2026, 12, 2), Names = [new("en", "Company day")] }];

        var november = Days(MonthViewBuilder.Build(2026, 11, entries, holidays, TestSettings.Create(), December9));
        var december = MonthViewBuilder.Build(2026, 12, entries, holidays, TestSettings.Create(), December9);
        var days = Days(december);

        Assert.Equal(DayStatus.Home, november[new(2026, 11, 2)].Status);
        Assert.Equal(DayStatus.Home, days[new(2026, 12, 2)].Status);
        Assert.Equal(DayStatus.Office, days[new(2026, 12, 3)].Status);
        Assert.Equal(1, december.Weeks[0].OfficeDays);
    }

    [Fact]
    public void FullHoliday_BeforeTrackingStart_IsStillAHoliday()
    {
        PublicHoliday[] holidays =
        [
            new() { Date = new(2026, 11, 3), Names = [new("en", "Company day")] },
            new() { Date = new(2026, 11, 4), Names = [new("en", "Company eve")], IsHalfDay = true },
        ];

        var days = Days(MonthViewBuilder.Build(2026, 11, [], holidays, TestSettings.Create(), December9));

        Assert.Equal(DayKind.Holiday, days[new(2026, 11, 3)].Kind);
        Assert.Equal(DayKind.Untracked, days[new(2026, 11, 4)].Kind);
        Assert.Equal("Company eve", Assert.Single(days[new(2026, 11, 4)].HolidayNames!).Name);
    }

    [Fact]
    public void MarkedEve_KeepsItsStatus()
    {
        DayEntry[] entries = [new() { Date = new(2026, 12, 31), Status = DayStatus.Office }];
        PublicHoliday[] holidays = [new() { Date = new(2026, 12, 31), Names = [new("en", "New Year's Eve")], IsHalfDay = true }];

        var day = Days(MonthViewBuilder.Build(2026, 12, entries, holidays, TestSettings.Create(), December9))[new(2026, 12, 31)];

        Assert.Equal((DayKind.HalfDayHoliday, DayStatus.Office), (day.Kind, day.Status));
    }

    private static Dictionary<DateOnly, CalendarDay> Days(MonthView view) =>
        view.Weeks.SelectMany(w => w.Days).OfType<CalendarDay>().ToDictionary(d => d.Date);
}
