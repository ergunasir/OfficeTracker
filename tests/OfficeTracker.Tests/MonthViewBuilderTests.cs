using OfficeTracker.Application.Calendar;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class MonthViewBuilderTests
{
    private static readonly DateOnly December9 = new(2026, 12, 9);

    [Fact]
    public void December2026_HasFiveRowsStartingOnTuesday()
    {
        var view = MonthViewBuilder.Build(2026, 12, [], [], TestSettings.Create(), December9);

        Assert.Equal(5, view.Weeks.Count);
        Assert.Null(view.Weeks[0].Days[0]);
        Assert.Equal(new DateOnly(2026, 12, 1), view.Weeks[0].Days[1]!.Date);
        Assert.Equal(new DateOnly(2026, 12, 31), view.Weeks[4].Days[3]!.Date);
        Assert.Null(view.Weeks[4].Days[4]);
        Assert.Equal(23, view.Weeks.SelectMany(w => w.Days).Count(d => d is not null));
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
        var days = view.Weeks.SelectMany(w => w.Days).OfType<CalendarDay>().ToList();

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
