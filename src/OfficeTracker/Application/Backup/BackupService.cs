using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using OfficeTracker.Application.Calendar;
using OfficeTracker.Application.Holidays;
using OfficeTracker.Application.Settings;
using OfficeTracker.Domain;

namespace OfficeTracker.Application.Backup;

/// <summary>
/// Exports all data to a JSON document and restores it. A restore replaces everything,
/// so the file is parsed and checked completely before anything is written.
/// </summary>
/// <param name="repository">Storage for entries, holidays and settings.</param>
/// <param name="timeProvider">Clock for the export timestamp.</param>
public sealed class BackupService(ITrackerRepository repository, TimeProvider timeProvider)
{
    /// <summary>Value of <see cref="BackupDocument.Format"/> in every backup.</summary>
    public const string FormatName = "officetracker-backup";

    /// <summary>Layout version this app writes and reads.</summary>
    public const int CurrentVersion = 2;

    /// <summary>The oldest layout still read. Version 1 had one name per holiday, in Turkish.</summary>
    public const int OldestVersion = 1;

    /// <summary>Largest file accepted for restore: far above a lifetime of entries.</summary>
    public const long MaxFileBytes = 1024 * 1024;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,

        // The file is downloaded, never embedded in HTML, so Turkish letters can stay readable.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,

        // Read back only what the app writes: numbers as numbers, statuses by name.
        NumberHandling = JsonNumberHandling.Strict,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
    };

    public static byte[] Serialize(BackupDocument document) => JsonSerializer.SerializeToUtf8Bytes(document, JsonOptions);

    /// <summary>
    /// Reads and checks a backup file without touching stored data.
    /// </summary>
    /// <param name="stream">The file contents.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The checked document.</returns>
    /// <exception cref="BackupException">The file is not a valid backup.</exception>
    public static async Task<BackupDocument> ParseAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        // Syntax first, so a broken file and a well-formed file with a wrong value get different messages.
        JsonDocument json;
        try
        {
            json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        }
        catch (JsonException ex)
        {
            throw new BackupException(BackupError.InvalidJson, ex);
        }

        using (json)
        {
            CheckHeader(json.RootElement);

            BackupDocument? document;
            try
            {
                document = json.Deserialize<BackupDocument>(JsonOptions);
            }
            catch (JsonException ex)
            {
                // A value of the wrong type, an unknown status or a date such as 2027-02-30.
                throw new BackupException(BackupError.InvalidValue, ex);
            }

            Check(document!);
            return document!;
        }
    }

    public async Task<BackupDocument> ExportAsync(CancellationToken cancellationToken = default)
    {
        var settings = await repository.GetSettingsAsync(cancellationToken);
        var holidays = await repository.GetHolidaysAsync(DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);
        var entries = await repository.GetEntriesAsync(DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);

        return new BackupDocument(
            FormatName,
            CurrentVersion,
            timeProvider.GetLocalNow(),
            new BackupSettings(
                settings.OfficeRatio,
                settings.RoundingTolerance,
                settings.ExcludeAnnualLeaveFromBase,
                settings.ExcludeSickLeaveFromBase,
                settings.TrackingStartDate),
            [.. holidays.OrderBy(h => h.Date).Select(ToBackup)],
            [.. entries.OrderBy(e => e.Date).Select(e => new BackupEntry(e.Date, e.Status))]);
    }

    /// <summary>
    /// Replaces all stored data with the document's contents.
    /// </summary>
    /// <param name="document">A document returned by <see cref="ParseAsync"/>.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the data is replaced.</returns>
    public async Task RestoreAsync(BackupDocument document, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        Check(document);

        var settings = new TrackerSettings
        {
            OfficeRatio = document.Settings.OfficeRatio,
            RoundingTolerance = document.Settings.RoundingTolerance,
            ExcludeAnnualLeaveFromBase = document.Settings.ExcludeAnnualLeaveFromBase,
            ExcludeSickLeaveFromBase = document.Settings.ExcludeSickLeaveFromBase,
            TrackingStartDate = document.Settings.TrackingStartDate,
        };

        var restored = document.Holidays
            .Select(h => new PublicHoliday { Date = h.Date, Names = NamesOf(h), IsHalfDay = h.IsHalfDay, IsProvisional = h.IsProvisional })
            .ToList();
        var holidays = HolidayCatalogSync.ForRestore(restored, HolidayCatalog.Entries);

        // Home is the default and is never stored, so such rows are dropped.
        var entries = document.Entries
            .Where(e => e.Status != DayStatus.Home)
            .Select(e => new DayEntry { Date = e.Date, Status = e.Status })
            .ToList();

        await repository.ReplaceAllAsync(settings, holidays, entries, cancellationToken);
    }

    // Format and version decide how the rest is read, so they are checked before any other value.
    private static void CheckHeader(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("format", out var format)
            || format.ValueKind != JsonValueKind.String
            || format.GetString() != FormatName)
        {
            throw new BackupException(BackupError.UnknownFormat);
        }

        if (!root.TryGetProperty("version", out var version)
            || version.ValueKind != JsonValueKind.Number
            || !version.TryGetInt32(out var number)
            || number is < OldestVersion or > CurrentVersion)
        {
            throw new BackupException(BackupError.UnsupportedVersion);
        }
    }

    private static void Check(BackupDocument document)
    {
        if (document.Format != FormatName)
        {
            throw new BackupException(BackupError.UnknownFormat);
        }

        if (document.Version is < OldestVersion or > CurrentVersion)
        {
            throw new BackupException(BackupError.UnsupportedVersion);
        }

        // Records from JSON can carry nulls despite the non-nullable annotations.
        if (document.Settings is null || document.Holidays is null || document.Entries is null
            || document.Holidays.Any(h => h is null) || document.Entries.Any(e => e is null))
        {
            throw new BackupException(BackupError.InvalidValue);
        }

        // Version 2 stores a name per language; the single Turkish name is read only from version 1 files.
        if (document.Version >= 2 && document.Holidays.Any(h => h.Names is null))
        {
            throw new BackupException(BackupError.InvalidValue);
        }

        try
        {
            SettingsService.Validate(new TrackerSettings
            {
                OfficeRatio = document.Settings.OfficeRatio,
                RoundingTolerance = document.Settings.RoundingTolerance,
                TrackingStartDate = document.Settings.TrackingStartDate,
            });

            foreach (var holiday in document.Holidays)
            {
                SettingsService.Validate(new PublicHoliday { Date = holiday.Date, Names = NamesOf(holiday) });
            }
        }
        catch (SettingsValidationException ex)
        {
            throw new BackupException(BackupError.InvalidValue, ex);
        }

        // The app never marks weekends. Marks before the tracking start or on a holiday are kept: the
        // app's own data has them after the start moves later or a holiday is added, and they count
        // again if that is undone.
        if (document.Entries.Any(e => !Enum.IsDefined(e.Status) || !SupportedYears.Contains(e.Date) || MonthViewBuilder.WeekdaySlot(e.Date) is null))
        {
            throw new BackupException(BackupError.InvalidValue);
        }

        if (HasDuplicates(document.Holidays.Select(h => h.Date)) || HasDuplicates(document.Entries.Select(e => e.Date)))
        {
            throw new BackupException(BackupError.DuplicateDate);
        }
    }

    private static BackupHoliday ToBackup(PublicHoliday holiday)
    {
        var names = new SortedDictionary<string, string>(StringComparer.Ordinal);
        holiday.Names.ForEach(n => names[n.Language] = n.Name);
        return new BackupHoliday(holiday.Date, names, holiday.IsHalfDay, holiday.IsProvisional);
    }

    // Version 1 files carry one Turkish name per holiday; later ones one name per language.
    private static List<HolidayName> NamesOf(BackupHoliday holiday) =>
        SettingsService.CleanNames(holiday.Names is { } names
            ? names.Select(n => new HolidayName(n.Key, n.Value ?? string.Empty))
            : [new HolidayName(Languages.Turkish, holiday.Name ?? string.Empty)]);

    private static bool HasDuplicates(IEnumerable<DateOnly> dates)
    {
        var seen = new HashSet<DateOnly>();
        return dates.Any(d => !seen.Add(d));
    }
}
