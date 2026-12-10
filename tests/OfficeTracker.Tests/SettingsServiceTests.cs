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
        _repository.Holidays.Add(new() { Date = new(2027, 3, 9), Name = "Arife", IsHalfDay = true, IsProvisional = true });

        await _service.SaveHolidayAsync(new() { Date = new(2027, 3, 8), Name = "  Arife  ", IsHalfDay = true }, new DateOnly(2027, 3, 9), Ct);

        var holiday = Assert.Single(_repository.Holidays);
        Assert.Equal(new DateOnly(2027, 3, 8), holiday.Date);
        Assert.Equal("Arife", holiday.Name);
        Assert.False(holiday.IsProvisional);
    }

    [Fact]
    public async Task SaveHoliday_OnAnotherHolidaysDate_IsRejected()
    {
        _repository.Holidays.Add(new() { Date = new(2027, 1, 1), Name = "Yılbaşı" });

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(
            () => _service.SaveHolidayAsync(new() { Date = new(2027, 1, 1), Name = "Başka" }, null, Ct));

        Assert.Equal(SettingsError.HolidayDateTaken, ex.Error);
    }

    [Theory]
    [InlineData("   ", SettingsError.HolidayNameRequired)]
    [InlineData(null, SettingsError.HolidayNameTooLong)]
    public async Task SaveHoliday_RejectsBadNames(string? name, SettingsError expected)
    {
        var holiday = new PublicHoliday { Date = new(2027, 2, 1), Name = name ?? new string('x', SettingsService.MaxHolidayNameLength + 1) };

        var ex = await Assert.ThrowsAsync<SettingsValidationException>(() => _service.SaveHolidayAsync(holiday, null, Ct));

        Assert.Equal(expected, ex.Error);
    }
}
