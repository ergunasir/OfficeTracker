using OfficeTracker.Application.Holidays;
using OfficeTracker.Application.Settings;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class SettingsServiceTests
{
    private readonly InMemoryRepository _repository = new();
    private readonly SettingsService _service;

    public SettingsServiceTests() => _service = new SettingsService(_repository);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(0, 0.1, SettingsError.RatioOutOfRange)]
    [InlineData(1.2, 0.1, SettingsError.RatioOutOfRange)]
    [InlineData(0.35, -0.1, SettingsError.ToleranceOutOfRange)]
    [InlineData(0.35, 1, SettingsError.ToleranceOutOfRange)]
    public async Task SaveSettings_RejectsOutOfRangeValues(double ratio, double tolerance, SettingsError expected)
    {
        var settings = new TrackerSettings { OfficeRatio = (decimal)ratio, RoundingTolerance = (decimal)tolerance };

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(() => _service.SaveSettingsAsync(settings, Ct));

        Assert.Equal(expected, ex.Error);
    }

    [Theory]
    [InlineData(0.0004, 0.1, SettingsError.TooManyDecimals)]
    [InlineData(0.35, 0.1234, SettingsError.TooManyDecimals)]
    public async Task SaveSettings_RejectsValuesTheDatabaseWouldRound(double ratio, double tolerance, SettingsError expected)
    {
        var settings = new TrackerSettings { OfficeRatio = (decimal)ratio, RoundingTolerance = (decimal)tolerance };

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(() => _service.SaveSettingsAsync(settings, Ct));

        Assert.Equal(expected, ex.Error);
    }

    [Theory]
    [InlineData(1999, 12, 31)]
    [InlineData(2101, 1, 1)]
    public async Task SaveSettings_RejectsAStartDateOutsideTheSupportedYears(int year, int month, int day)
    {
        var settings = new TrackerSettings { TrackingStartDate = new(year, month, day) };

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(() => _service.SaveSettingsAsync(settings, Ct));

        Assert.Equal(SettingsError.DateOutOfRange, ex.Error);
    }

    [Fact]
    public async Task SaveHoliday_RejectsADateOutsideTheSupportedYears()
    {
        var ex = await Assert.ThrowsAsync<SettingsValidationException>(
            () => _service.SaveHolidayAsync(new() { Date = new(3000, 1, 1), Names = [new("tr", "Uzak")] }, null, Ct));

        Assert.Equal(SettingsError.DateOutOfRange, ex.Error);
    }

    [Fact]
    public async Task SaveSettings_StoresValidValues()
    {
        await _service.SaveSettingsAsync(new TrackerSettings { OfficeRatio = 0.5m, ExcludeSickLeaveFromBase = false }, Ct);

        Assert.Equal(0.5m, _repository.Settings.OfficeRatio);
        Assert.False(_repository.Settings.ExcludeSickLeaveFromBase);
    }

    [Fact]
    public async Task SaveHoliday_MovingADate_ReplacesTheOldOne()
    {
        _repository.Holidays.Add(new() { Date = new(2027, 3, 9), Names = [new("tr", "Arife")], IsHalfDay = true, IsProvisional = true });

        await _service.SaveHolidayAsync(new() { Date = new(2027, 3, 8), Names = [new("tr", "  Arife  ")], IsHalfDay = true }, new DateOnly(2027, 3, 9), Ct);

        var holiday = Assert.Single(_repository.VisibleHolidays);
        Assert.Equal(new DateOnly(2027, 3, 8), holiday.Date);
        Assert.Equal("Arife", Assert.Single(holiday.Names).Name);
        Assert.False(holiday.IsProvisional);
        Assert.Equal(HolidaySource.User, holiday.Source);
    }

    [Fact]
    public async Task DeleteHoliday_OnACatalogDate_HidesItSoTheCatalogDoesNotBringItBack()
    {
        _repository.Holidays.Add(HolidayCatalog.Entries.First(h => h.Date == new DateOnly(2027, 1, 1)).ToHoliday());

        await _service.DeleteHolidayAsync(new DateOnly(2027, 1, 1), Ct);

        Assert.Empty(await _service.GetHolidaysAsync(2027, Ct));
        Assert.True(Assert.Single(_repository.Holidays) is { IsHidden: true, Source: HolidaySource.Catalog });
        Assert.DoesNotContain(HolidayCatalogSync.Apply(_repository.Holidays, HolidayCatalog.Entries).Added, h => h.Date == new DateOnly(2027, 1, 1));
    }

    [Fact]
    public async Task DeleteHoliday_OnAUserDate_DeletesIt()
    {
        _repository.Holidays.Add(new() { Date = new(2027, 2, 1), Names = [new("tr", "Şirket tatili")], Source = HolidaySource.User });

        await _service.DeleteHolidayAsync(new DateOnly(2027, 2, 1), Ct);

        Assert.Empty(_repository.Holidays);
    }

    [Fact]
    public async Task SaveHoliday_OnAHiddenDate_ShowsItAgainAsTheUsersVersion()
    {
        _repository.Holidays.Add(new() { Date = new(2027, 1, 1), Names = [new("tr", "Yılbaşı")], Source = HolidaySource.Catalog, IsHidden = true });

        await _service.SaveHolidayAsync(new() { Date = new(2027, 1, 1), Names = [new("tr", "Yeni yıl")] }, null, Ct);

        var saved = Assert.Single(_repository.Holidays);
        Assert.True(saved is { IsHidden: false, Source: HolidaySource.User });
        Assert.Equal("Yeni yıl", Assert.Single(saved.Names).Name);
    }

    [Fact]
    public async Task SaveHoliday_OnAnotherHolidaysDate_IsRejected()
    {
        _repository.Holidays.Add(new() { Date = new(2027, 1, 1), Names = [new("tr", "Yılbaşı")] });

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(
            () => _service.SaveHolidayAsync(new() { Date = new(2027, 1, 1), Names = [new("tr", "Başka")] }, null, Ct));

        Assert.Equal(SettingsError.HolidayDateTaken, ex.Error);
    }

    [Fact]
    public async Task SaveHoliday_KeepsOneNamePerLanguage_AndDropsEmptyOnes()
    {
        await _service.SaveHolidayAsync(new() { Date = new(2027, 2, 1), Names = [new("EN", " Company day "), new("tr", " ")] }, null, Ct);

        var saved = Assert.Single(_repository.Holidays);
        Assert.True(Assert.Single(saved.Names) is { Language: "en", Name: "Company day" });
        Assert.Equal("Company day", saved.NameFor("tr"));
    }

    [Theory]
    [InlineData("de")]
    [InlineData("")]
    public async Task SaveHoliday_RejectsAnUnsupportedLanguage(string language)
    {
        var ex = await Assert.ThrowsAsync<SettingsValidationException>(
            () => _service.SaveHolidayAsync(new() { Date = new(2027, 2, 1), Names = [new(language, "Feiertag")] }, null, Ct));

        Assert.Equal(SettingsError.HolidayLanguageInvalid, ex.Error);
    }

    [Theory]
    [InlineData("   ", SettingsError.HolidayNameRequired)]
    [InlineData(null, SettingsError.HolidayNameTooLong)]
    public async Task SaveHoliday_RejectsBadNames(string? name, SettingsError expected)
    {
        var holiday = new PublicHoliday
        {
            Date = new(2027, 2, 1),
            Names = [new("en", "  "), new("tr", name ?? new string('x', SettingsService.MaxHolidayNameLength + 1))],
        };

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(() => _service.SaveHolidayAsync(holiday, null, Ct));

        Assert.Equal(expected, ex.Error);
    }

    [Theory]
    [InlineData(false, DayStatus.Office)]
    [InlineData(true, null)]
    public async Task SaveHoliday_OverAMarkedTrackedDay_ReportsTheMarkOnlyForFullDays(bool halfDay, DayStatus? expected)
    {
        _repository.Entries[new(2027, 2, 1)] = new() { Date = new(2027, 2, 1), Status = DayStatus.Office };

        var hidden = await _service.SaveHolidayAsync(new() { Date = new(2027, 2, 1), Names = [new("en", "Company day")], IsHalfDay = halfDay }, null, Ct);

        Assert.Equal(expected, hidden);
        Assert.True(_repository.Entries.ContainsKey(new(2027, 2, 1)));
    }

    [Fact]
    public async Task SaveHoliday_OnAnUnmarkedOrUntrackedDay_ReportsNothing()
    {
        _repository.Entries[new(2026, 11, 2)] = new() { Date = new(2026, 11, 2), Status = DayStatus.Office };

        var beforeStart = await _service.SaveHolidayAsync(new() { Date = new(2026, 11, 2), Names = [new("en", "Old day")] }, null, Ct);
        var unmarked = await _service.SaveHolidayAsync(new() { Date = new(2027, 2, 2), Names = [new("en", "Empty day")] }, null, Ct);

        Assert.Null(beforeStart);
        Assert.Null(unmarked);
    }
}
