using System.Text;
using OfficeTracker.Application.Backup;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class BackupServiceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ExportThenRestore_RoundTripsAllData()
    {
        var source = new InMemoryRepository { Settings = new TrackerSettings { OfficeRatio = 0.4m } };
        source.Holidays.Add(new() { Date = new(2027, 3, 9), Names = [new("tr", "Arife")], IsHalfDay = true, IsProvisional = true });
        source.Entries[new(2026, 12, 1)] = new() { Date = new(2026, 12, 1), Status = DayStatus.Office };
        source.Entries[new(2026, 12, 2)] = new() { Date = new(2026, 12, 2), Status = DayStatus.SickLeave };

        var bytes = BackupService.Serialize(await new BackupService(source, TimeProvider.System).ExportAsync(Ct));
        var document = await BackupService.ParseAsync(new MemoryStream(bytes), Ct);

        var target = new InMemoryRepository();
        target.Entries[new(2026, 11, 30)] = new() { Date = new(2026, 11, 30), Status = DayStatus.Office };
        await new BackupService(target, TimeProvider.System).RestoreAsync(document, Ct);

        Assert.Equal(0.4m, target.Settings.OfficeRatio);
        var holiday = Assert.Single(target.VisibleHolidays);
        Assert.True(holiday is { IsHalfDay: true, IsProvisional: true, Source: HolidaySource.User });
        Assert.Equal("Arife", Assert.Single(holiday.Names).Name);
        Assert.Equal([new(2026, 12, 1), new(2026, 12, 2)], target.Entries.Keys.Order());
        Assert.Equal(DayStatus.SickLeave, target.Entries[new(2026, 12, 2)].Status);
    }

    [Fact]
    public async Task Export_WritesReadableJsonWithEnumNames()
    {
        var source = new InMemoryRepository();
        source.Entries[new(2026, 12, 1)] = new() { Date = new(2026, 12, 1), Status = DayStatus.AnnualLeave };
        source.Holidays.Add(new() { Date = new(2027, 1, 1), Names = [new("tr", "Yılbaşı"), new("en", "New Year's Day")] });

        var json = Encoding.UTF8.GetString(BackupService.Serialize(await new BackupService(source, TimeProvider.System).ExportAsync(Ct)));

        Assert.Contains("\"format\": \"officetracker-backup\"", json, StringComparison.Ordinal);
        Assert.Contains("\"date\": \"2026-12-01\"", json, StringComparison.Ordinal);
        Assert.Contains("\"status\": \"AnnualLeave\"", json, StringComparison.Ordinal);
        Assert.Contains("\"version\": 2", json, StringComparison.Ordinal);
        Assert.Contains("\"en\": \"New Year's Day\"", json, StringComparison.Ordinal);
        Assert.Contains("\"tr\": \"Yılbaşı\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"name\":", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RestoreVersion1_ReadsNamesAsTurkish_AndCompletesCatalogHolidays()
    {
        const string Json = """
            {"format":"officetracker-backup","version":1,
             "settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},
             "holidays":[{"date":"2027-01-01","name":"Yılbaşı"},{"date":"2027-02-01","name":"Şirket tatili"}],
             "entries":[]}
            """;
        var document = await BackupService.ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(Json)), Ct);
        var target = new InMemoryRepository();

        await new BackupService(target, TimeProvider.System).RestoreAsync(document, Ct);

        var holidays = target.VisibleHolidays.ToDictionary(h => h.Date);
        Assert.True(holidays[new(2027, 1, 1)] is { Source: HolidaySource.Catalog });
        Assert.Equal("New Year's Day", holidays[new(2027, 1, 1)].NameFor("en"));
        Assert.True(holidays[new(2027, 2, 1)] is { Source: HolidaySource.User });
        Assert.Equal("tr", Assert.Single(holidays[new(2027, 2, 1)].Names).Language);
    }

    [Fact]
    public async Task Restore_KeepsMarksBeforeTheStartAndOnHolidays_AndIgnoresOldNotes()
    {
        const string Json = """
            {"format":"officetracker-backup","version":2,
             "settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},
             "holidays":[{"date":"2027-02-01","names":{"en":"Company day"}}],
             "entries":[{"date":"2026-11-02","status":"Office","note":"old"},{"date":"2027-02-01","status":"SickLeave"}]}
            """;
        var document = await BackupService.ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(Json)), Ct);
        var target = new InMemoryRepository();

        await new BackupService(target, TimeProvider.System).RestoreAsync(document, Ct);

        Assert.Equal([new(2026, 11, 2), new(2027, 2, 1)], target.Entries.Keys.Order());
    }

    [Theory]
    [InlineData("not json", BackupError.InvalidJson)]
    [InlineData("""{"format":"officetracker-backup","version":2,""", BackupError.InvalidJson)]
    [InlineData("[]", BackupError.UnknownFormat)]
    [InlineData("""{"version":2}""", BackupError.UnknownFormat)]
    [InlineData("""{"format":"officetracker-backup","version":"2"}""", BackupError.UnsupportedVersion)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":"0.35","roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[{"date":"2026-12-01","status":2}]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[{"date":"2026-12-01","status":"Vacation"}]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[{"date":"2027-02-30","status":"Office"}]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[{"date":"2027-01-01","name":"Yılbaşı"}],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData("""{"format":"something-else","version":1}""", BackupError.UnknownFormat)]
    [InlineData("""{"format":"officetracker-backup","version":3}""", BackupError.UnsupportedVersion)]
    [InlineData("""{"format":"officetracker-backup","version":0}""", BackupError.UnsupportedVersion)]
    [InlineData("""{"format":"officetracker-backup","version":1}""", BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":1,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[{"date":"2026-12-01","status":"Office"},{"date":"2026-12-01","status":"Office"}]}""",
        BackupError.DuplicateDate)]
    [InlineData(
        """{"format":"officetracker-backup","version":1,"settings":{"officeRatio":5,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":1,"settings":{"officeRatio":0.0004,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":1,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"1900-01-01"},"holidays":[],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":1,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[{"date":"2200-01-01","status":"Office"}]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":1,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[{"date":"2027-01-01","name":" "}],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[{"date":"2027-01-01","names":{"de":"Neujahr"}}],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[{"date":"2027-01-01","names":{"tr":"Yılbaşı","TR":"Yeni yıl"}}],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[{"date":"2027-01-01","names":{"en":" "}}],"entries":[]}""",
        BackupError.InvalidValue)]
    [InlineData(
        """{"format":"officetracker-backup","version":2,"settings":{"officeRatio":0.35,"roundingTolerance":0.1,"trackingStartDate":"2026-11-16"},"holidays":[],"entries":[{"date":"2027-06-05","status":"Office"}]}""",
        BackupError.InvalidValue)]
    public async Task Parse_RejectsBadFiles(string json, BackupError expected)
    {
        var ex = await Assert.ThrowsAsync<BackupException>(
            () => BackupService.ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(json)), Ct));

        Assert.Equal(expected, ex.Error);
    }
}
