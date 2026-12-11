using OfficeTracker.Domain;
using static OfficeTracker.Application.Holidays.OfficialNames;

namespace OfficeTracker.Application.Holidays;

/// <summary>
/// The built-in Turkish public holidays for 2026–2035, as published in the official "Resmi Tatiller"
/// lists of the Presidency of Religious Affairs (vakithesaplama.diyanet.gov.tr). Days that coincide are
/// merged into one full-day entry. <see cref="HolidayCatalogSync"/> keeps the database in step with this
/// list without overriding the user's own changes.
/// </summary>
public static class HolidayCatalog
{
    private static readonly CatalogHoliday[] All =
    [
        // 2026
        Full(2026, 1, 1, NewYear),
        Half(2026, 3, 19, RamadanEve),
        Full(2026, 3, 20, Ramadan1),
        Full(2026, 3, 21, Ramadan2),
        Full(2026, 3, 22, Ramadan3),
        Full(2026, 4, 23, NationalSovereignty),
        Full(2026, 5, 1, Labour),
        Full(2026, 5, 19, YouthAndSports),
        Half(2026, 5, 26, SacrificeEve),
        Full(2026, 5, 27, Sacrifice1),
        Full(2026, 5, 28, Sacrifice2),
        Full(2026, 5, 29, Sacrifice3),
        Full(2026, 5, 30, Sacrifice4),
        Full(2026, 7, 15, Democracy),
        Full(2026, 8, 30, Victory),
        Half(2026, 10, 28, RepublicEve),
        Full(2026, 10, 29, Republic),

        // 2027
        Full(2027, 1, 1, NewYear),
        Half(2027, 3, 8, RamadanEve),
        Full(2027, 3, 9, Ramadan1),
        Full(2027, 3, 10, Ramadan2),
        Full(2027, 3, 11, Ramadan3),
        Full(2027, 4, 23, NationalSovereignty),
        Full(2027, 5, 1, Labour),
        Half(2027, 5, 15, SacrificeEve),
        Full(2027, 5, 16, Sacrifice1),
        Full(2027, 5, 17, Sacrifice2),
        Full(2027, 5, 18, Sacrifice3),
        Full(2027, 5, 19, YouthAndSports.And(Sacrifice4)),
        Full(2027, 7, 15, Democracy),
        Full(2027, 8, 30, Victory),
        Half(2027, 10, 28, RepublicEve),
        Full(2027, 10, 29, Republic),

        // 2028
        Full(2028, 1, 1, NewYear),
        Half(2028, 2, 25, RamadanEve),
        Full(2028, 2, 26, Ramadan1),
        Full(2028, 2, 27, Ramadan2),
        Full(2028, 2, 28, Ramadan3),
        Full(2028, 4, 23, NationalSovereignty),
        Full(2028, 5, 1, Labour),
        Half(2028, 5, 4, SacrificeEve),
        Full(2028, 5, 5, Sacrifice1),
        Full(2028, 5, 6, Sacrifice2),
        Full(2028, 5, 7, Sacrifice3),
        Full(2028, 5, 8, Sacrifice4),
        Full(2028, 5, 19, YouthAndSports),
        Full(2028, 7, 15, Democracy),
        Full(2028, 8, 30, Victory),
        Half(2028, 10, 28, RepublicEve),
        Full(2028, 10, 29, Republic),

        // 2029
        Full(2029, 1, 1, NewYear),
        Half(2029, 2, 13, RamadanEve),
        Full(2029, 2, 14, Ramadan1),
        Full(2029, 2, 15, Ramadan2),
        Full(2029, 2, 16, Ramadan3),
        Full(2029, 4, 23, NationalSovereignty.And(SacrificeEve)),
        Full(2029, 4, 24, Sacrifice1),
        Full(2029, 4, 25, Sacrifice2),
        Full(2029, 4, 26, Sacrifice3),
        Full(2029, 4, 27, Sacrifice4),
        Full(2029, 5, 1, Labour),
        Full(2029, 5, 19, YouthAndSports),
        Full(2029, 7, 15, Democracy),
        Full(2029, 8, 30, Victory),
        Half(2029, 10, 28, RepublicEve),
        Full(2029, 10, 29, Republic),

        // 2030
        Full(2030, 1, 1, NewYear),
        Half(2030, 2, 3, RamadanEve),
        Full(2030, 2, 4, Ramadan1),
        Full(2030, 2, 5, Ramadan2),
        Full(2030, 2, 6, Ramadan3),
        Half(2030, 4, 12, SacrificeEve),
        Full(2030, 4, 13, Sacrifice1),
        Full(2030, 4, 14, Sacrifice2),
        Full(2030, 4, 15, Sacrifice3),
        Full(2030, 4, 16, Sacrifice4),
        Full(2030, 4, 23, NationalSovereignty),
        Full(2030, 5, 1, Labour),
        Full(2030, 5, 19, YouthAndSports),
        Full(2030, 7, 15, Democracy),
        Full(2030, 8, 30, Victory),
        Half(2030, 10, 28, RepublicEve),
        Full(2030, 10, 29, Republic),

        // 2031
        Full(2031, 1, 1, NewYear),
        Half(2031, 1, 23, RamadanEve),
        Full(2031, 1, 24, Ramadan1),
        Full(2031, 1, 25, Ramadan2),
        Full(2031, 1, 26, Ramadan3),
        Half(2031, 4, 1, SacrificeEve),
        Full(2031, 4, 2, Sacrifice1),
        Full(2031, 4, 3, Sacrifice2),
        Full(2031, 4, 4, Sacrifice3),
        Full(2031, 4, 5, Sacrifice4),
        Full(2031, 4, 23, NationalSovereignty),
        Full(2031, 5, 1, Labour),
        Full(2031, 5, 19, YouthAndSports),
        Full(2031, 7, 15, Democracy),
        Full(2031, 8, 30, Victory),
        Half(2031, 10, 28, RepublicEve),
        Full(2031, 10, 29, Republic),

        // 2032
        Full(2032, 1, 1, NewYear),
        Half(2032, 1, 13, RamadanEve),
        Full(2032, 1, 14, Ramadan1),
        Full(2032, 1, 15, Ramadan2),
        Full(2032, 1, 16, Ramadan3),
        Half(2032, 3, 21, SacrificeEve),
        Full(2032, 3, 22, Sacrifice1),
        Full(2032, 3, 23, Sacrifice2),
        Full(2032, 3, 24, Sacrifice3),
        Full(2032, 3, 25, Sacrifice4),
        Full(2032, 4, 23, NationalSovereignty),
        Full(2032, 5, 1, Labour),
        Full(2032, 5, 19, YouthAndSports),
        Full(2032, 7, 15, Democracy),
        Full(2032, 8, 30, Victory),
        Half(2032, 10, 28, RepublicEve),
        Full(2032, 10, 29, Republic),

        // 2033
        Full(2033, 1, 1, NewYear.And(RamadanEve)),
        Full(2033, 1, 2, Ramadan1),
        Full(2033, 1, 3, Ramadan2),
        Full(2033, 1, 4, Ramadan3),
        Half(2033, 3, 10, SacrificeEve),
        Full(2033, 3, 11, Sacrifice1),
        Full(2033, 3, 12, Sacrifice2),
        Full(2033, 3, 13, Sacrifice3),
        Full(2033, 3, 14, Sacrifice4),
        Full(2033, 4, 23, NationalSovereignty),
        Full(2033, 5, 1, Labour),
        Full(2033, 5, 19, YouthAndSports),
        Full(2033, 7, 15, Democracy),
        Full(2033, 8, 30, Victory),
        Half(2033, 10, 28, RepublicEve),
        Full(2033, 10, 29, Republic),
        Half(2033, 12, 22, RamadanEve),
        Full(2033, 12, 23, Ramadan1),
        Full(2033, 12, 24, Ramadan2),
        Full(2033, 12, 25, Ramadan3),

        // 2034
        Full(2034, 1, 1, NewYear),
        Half(2034, 2, 28, SacrificeEve),
        Full(2034, 3, 1, Sacrifice1),
        Full(2034, 3, 2, Sacrifice2),
        Full(2034, 3, 3, Sacrifice3),
        Full(2034, 3, 4, Sacrifice4),
        Full(2034, 4, 23, NationalSovereignty),
        Full(2034, 5, 1, Labour),
        Full(2034, 5, 19, YouthAndSports),
        Full(2034, 7, 15, Democracy),
        Full(2034, 8, 30, Victory),
        Half(2034, 10, 28, RepublicEve),
        Full(2034, 10, 29, Republic),
        Half(2034, 12, 11, RamadanEve),
        Full(2034, 12, 12, Ramadan1),
        Full(2034, 12, 13, Ramadan2),
        Full(2034, 12, 14, Ramadan3),

        // 2035
        Full(2035, 1, 1, NewYear),
        Half(2035, 2, 17, SacrificeEve),
        Full(2035, 2, 18, Sacrifice1),
        Full(2035, 2, 19, Sacrifice2),
        Full(2035, 2, 20, Sacrifice3),
        Full(2035, 2, 21, Sacrifice4),
        Full(2035, 4, 23, NationalSovereignty),
        Full(2035, 5, 1, Labour),
        Full(2035, 5, 19, YouthAndSports),
        Full(2035, 7, 15, Democracy),
        Full(2035, 8, 30, Victory),
        Half(2035, 10, 28, RepublicEve),
        Full(2035, 10, 29, Republic),
        Half(2035, 11, 30, RamadanEve),
        Full(2035, 12, 1, Ramadan1),
        Full(2035, 12, 2, Ramadan2),
        Full(2035, 12, 3, Ramadan3),
    ];

    private static readonly HashSet<DateOnly> Dates = [.. All.Select(h => h.Date)];

    /// <summary>Gets the catalog entries in date order.</summary>
    public static IReadOnlyList<CatalogHoliday> Entries => All;

    /// <summary>Returns whether the catalog has a holiday on the date.</summary>
    /// <param name="date">The date to look up.</param>
    /// <returns>True when the date is an official holiday in the catalog.</returns>
    public static bool Contains(DateOnly date) => Dates.Contains(date);

    private static CatalogHoliday Full(int year, int month, int day, CatalogName name) =>
        new(new DateOnly(year, month, day), name, IsHalfDay: false);

    private static CatalogHoliday Half(int year, int month, int day, CatalogName name) =>
        new(new DateOnly(year, month, day), name, IsHalfDay: true);
}
