using OfficeTracker.Application;
using OfficeTracker.Application.Entries;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class DayEntryServiceTests
{
    private readonly InMemoryRepository _repository = new();
    private readonly DayEntryService _service;

    public DayEntryServiceTests()
    {
        _repository.Holidays.Add(new() { Date = new(2026, 12, 25), Names = [new("tr", "Test Bayramı")] });
        _repository.Holidays.Add(new() { Date = new(2026, 12, 24), Names = [new("tr", "Test Arifesi")], IsHalfDay = true });
        _service = new DayEntryService(_repository);
    }

    [Fact]
    public async Task Office_IsStored()
    {
        await _service.SetStatusAsync(new(2026, 12, 1), DayStatus.Office, TestContext.Current.CancellationToken);

        Assert.Equal(DayStatus.Office, _repository.Entries[new(2026, 12, 1)].Status);
    }

    [Fact]
    public async Task SeveralDays_AreAllStored_EvesIncluded()
    {
        DateOnly[] days = [new(2026, 12, 21), new(2026, 12, 22), new(2026, 12, 24)];

        await _service.SetStatusesAsync(days, DayStatus.Office, TestContext.Current.CancellationToken);

        Assert.Equal(days, _repository.Entries.Keys.Order());
    }

    [Fact]
    public async Task SeveralDays_WithOneHoliday_StoresNothing()
    {
        DateOnly[] days = [new(2026, 12, 21), new(2026, 12, 25)];

        var ex = await Assert.ThrowsAsync<DayNotMarkableException>(
            () => _service.SetStatusesAsync(days, DayStatus.Office, TestContext.Current.CancellationToken));

        Assert.Equal(new DateOnly(2026, 12, 25), ex.Day);
        Assert.Empty(_repository.Entries);
    }

    [Fact]
    public async Task Home_RemovesTheEntry()
    {
        await _service.SetStatusAsync(new(2026, 12, 1), DayStatus.Office, TestContext.Current.CancellationToken);
        await _service.SetStatusAsync(new(2026, 12, 1), DayStatus.Home, TestContext.Current.CancellationToken);

        Assert.Empty(_repository.Entries);
    }

    [Fact]
    public async Task HalfDayHoliday_CanBeMarked()
    {
        await _service.SetStatusAsync(new(2026, 12, 24), DayStatus.AnnualLeave, TestContext.Current.CancellationToken);

        Assert.Equal(DayStatus.AnnualLeave, _repository.Entries[new(2026, 12, 24)].Status);
    }

    [Theory]
    [InlineData(2026, 12, 5, DayNotMarkableReason.Weekend)]
    [InlineData(2026, 12, 25, DayNotMarkableReason.Holiday)]
    [InlineData(2026, 11, 13, DayNotMarkableReason.BeforeTrackingStart)]
    public async Task WeekendHolidayOrUntrackedDay_IsRejected(int year, int month, int day, DayNotMarkableReason reason)
    {
        var ex = await Assert.ThrowsAsync<DayNotMarkableException>(
            () => _service.SetStatusAsync(new(year, month, day), DayStatus.Office, TestContext.Current.CancellationToken));

        Assert.Equal(reason, ex.Reason);
        Assert.Empty(_repository.Entries);
    }
}
