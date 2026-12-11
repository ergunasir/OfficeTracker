using System.Globalization;
using Microsoft.Extensions.Localization;
using OfficeTracker.Application.Entries;
using OfficeTracker.Application.Summaries;
using OfficeTracker.Domain;

namespace OfficeTracker.Components.Calendar;

/// <summary>
/// Display text and CSS hooks for the calendar UI. Text comes from the shared resources
/// and numbers and dates follow the current culture.
/// </summary>
internal static class Labels
{
    public static readonly DayStatus[] PickableStatuses =
        [DayStatus.Office, DayStatus.Home, DayStatus.AnnualLeave, DayStatus.SickLeave];

    /// <summary>Gets abbreviated Monday-to-Friday names in the current culture.</summary>
    public static IEnumerable<string> WeekdayHeaders =>
        Culture.DateTimeFormat.AbbreviatedDayNames.Skip(1).Take(5);

    private static CultureInfo Culture => CultureInfo.CurrentCulture;

    public static string Status(IStringLocalizer l, DayStatus status) => l[$"Status.{status}"];

    /// <summary>Picks the stored holiday name for the current UI language; see <see cref="Domain.HolidayName.Pick"/>.</summary>
    /// <param name="names">The holiday's names.</param>
    /// <returns>The name to show.</returns>
    public static string HolidayName(IEnumerable<HolidayName> names) =>
        Domain.HolidayName.Pick(names, CultureInfo.CurrentUICulture.Name);

    /// <summary>Gets a language's own name with a capital first letter, such as "English" or "Türkçe".</summary>
    /// <param name="language">A code from <see cref="Languages.Supported"/>.</param>
    /// <returns>The display name.</returns>
    public static string LanguageName(string language)
    {
        var culture = CultureInfo.GetCultureInfo(language);
        var name = culture.NativeName;
        return name.Length == 0 ? language : char.ToUpper(name[0], culture) + name[1..];
    }

    public static string StatusCss(DayStatus status) => status switch
    {
        DayStatus.Office => "office",
        DayStatus.AnnualLeave => "leave",
        DayStatus.SickLeave => "sick",
        _ => "home",
    };

    public static string Month(IStringLocalizer l, int year, int month) =>
        new DateOnly(year, month, 1).ToString(l["Format.Month"], Culture);

    public static string MonthAbbreviation(int month) => Culture.DateTimeFormat.AbbreviatedMonthNames[month - 1];

    public static string LongDate(IStringLocalizer l, DateOnly date) => date.ToString(l["Format.LongDate"], Culture);

    /// <summary>Formats a date with its year, for a day that may belong to another year than the page.</summary>
    /// <param name="l">The localizer.</param>
    /// <param name="date">The date.</param>
    /// <returns>The localized date with weekday and year.</returns>
    public static string FullDate(IStringLocalizer l, DateOnly date) => date.ToString(l["Format.FullDate"], Culture);

    public static string Number(decimal value) => value.ToString("0.##", Culture);

    public static string Percent(decimal ratio) => ratio.ToString("P1", Culture);

    /// <summary>
    /// Picks <c>{key}.One</c> for a count of one and <c>{key}.Other</c> otherwise.
    /// </summary>
    /// <param name="l">The localizer.</param>
    /// <param name="key">The key without the plural suffix.</param>
    /// <param name="count">The number to format into the text.</param>
    /// <returns>The localized text.</returns>
    public static string Plural(IStringLocalizer l, string key, int count) =>
        l[count == 1 ? $"{key}.One" : $"{key}.Other", count];

    public static string Headline(IStringLocalizer l, MonthlySummary summary) => summary.Status switch
    {
        SummaryStatus.Achieved => l["Headline.Achieved"],
        SummaryStatus.OnTrack => l["Headline.OnTrack"],
        SummaryStatus.NeedsPlanning => Plural(l, "Headline.NeedsPlanning", summary.RemainingDays),
        SummaryStatus.Unreachable when summary.AvailableDays == 0 => Plural(l, "Headline.Missed", summary.RemainingDays),
        SummaryStatus.Unreachable => l["Headline.Unreachable", summary.RemainingDays, summary.AvailableDays],
        _ => l["Headline.NotTracked"],
    };

    public static string StatusCss(SummaryStatus status) => status switch
    {
        SummaryStatus.Achieved or SummaryStatus.OnTrack => "good",
        SummaryStatus.NeedsPlanning => "warn",
        SummaryStatus.Unreachable => "bad",
        _ => "neutral",
    };

    public static string ProgressCss(MonthProgress progress) => progress switch
    {
        MonthProgress.Achieved => "achieved",
        MonthProgress.Missed => "missed",
        MonthProgress.Open => "open",
        _ => "not-tracked",
    };

    public static string Error(IStringLocalizer l, DayNotMarkableReason reason) => l[$"Error.{reason}"];
}
