using OfficeTracker.Domain;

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
        Full(2026, 1, 1, "Yılbaşı"),
        Half(2026, 3, 19, "Ramazan Bayramı Arifesi"),
        Full(2026, 3, 20, "Ramazan Bayramı 1. Gün"),
        Full(2026, 3, 21, "Ramazan Bayramı 2. Gün"),
        Full(2026, 3, 22, "Ramazan Bayramı 3. Gün"),
        Full(2026, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2026, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2026, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Half(2026, 5, 26, "Kurban Bayramı Arifesi"),
        Full(2026, 5, 27, "Kurban Bayramı 1. Gün"),
        Full(2026, 5, 28, "Kurban Bayramı 2. Gün"),
        Full(2026, 5, 29, "Kurban Bayramı 3. Gün"),
        Full(2026, 5, 30, "Kurban Bayramı 4. Gün"),
        Full(2026, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2026, 8, 30, "Zafer Bayramı"),
        Half(2026, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2026, 10, 29, "Cumhuriyet Bayramı"),

        // 2027
        Full(2027, 1, 1, "Yılbaşı"),
        Half(2027, 3, 8, "Ramazan Bayramı Arifesi"),
        Full(2027, 3, 9, "Ramazan Bayramı 1. Gün"),
        Full(2027, 3, 10, "Ramazan Bayramı 2. Gün"),
        Full(2027, 3, 11, "Ramazan Bayramı 3. Gün"),
        Full(2027, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2027, 5, 1, "Emek ve Dayanışma Günü"),
        Half(2027, 5, 15, "Kurban Bayramı Arifesi"),
        Full(2027, 5, 16, "Kurban Bayramı 1. Gün"),
        Full(2027, 5, 17, "Kurban Bayramı 2. Gün"),
        Full(2027, 5, 18, "Kurban Bayramı 3. Gün"),
        Full(2027, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı / Kurban Bayramı 4. Gün"),
        Full(2027, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2027, 8, 30, "Zafer Bayramı"),
        Half(2027, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2027, 10, 29, "Cumhuriyet Bayramı"),

        // 2028
        Full(2028, 1, 1, "Yılbaşı"),
        Half(2028, 2, 25, "Ramazan Bayramı Arifesi"),
        Full(2028, 2, 26, "Ramazan Bayramı 1. Gün"),
        Full(2028, 2, 27, "Ramazan Bayramı 2. Gün"),
        Full(2028, 2, 28, "Ramazan Bayramı 3. Gün"),
        Full(2028, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2028, 5, 1, "Emek ve Dayanışma Günü"),
        Half(2028, 5, 4, "Kurban Bayramı Arifesi"),
        Full(2028, 5, 5, "Kurban Bayramı 1. Gün"),
        Full(2028, 5, 6, "Kurban Bayramı 2. Gün"),
        Full(2028, 5, 7, "Kurban Bayramı 3. Gün"),
        Full(2028, 5, 8, "Kurban Bayramı 4. Gün"),
        Full(2028, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2028, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2028, 8, 30, "Zafer Bayramı"),
        Half(2028, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2028, 10, 29, "Cumhuriyet Bayramı"),

        // 2029
        Full(2029, 1, 1, "Yılbaşı"),
        Half(2029, 2, 13, "Ramazan Bayramı Arifesi"),
        Full(2029, 2, 14, "Ramazan Bayramı 1. Gün"),
        Full(2029, 2, 15, "Ramazan Bayramı 2. Gün"),
        Full(2029, 2, 16, "Ramazan Bayramı 3. Gün"),
        Full(2029, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı / Kurban Bayramı Arifesi"),
        Full(2029, 4, 24, "Kurban Bayramı 1. Gün"),
        Full(2029, 4, 25, "Kurban Bayramı 2. Gün"),
        Full(2029, 4, 26, "Kurban Bayramı 3. Gün"),
        Full(2029, 4, 27, "Kurban Bayramı 4. Gün"),
        Full(2029, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2029, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2029, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2029, 8, 30, "Zafer Bayramı"),
        Half(2029, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2029, 10, 29, "Cumhuriyet Bayramı"),

        // 2030
        Full(2030, 1, 1, "Yılbaşı"),
        Half(2030, 2, 3, "Ramazan Bayramı Arifesi"),
        Full(2030, 2, 4, "Ramazan Bayramı 1. Gün"),
        Full(2030, 2, 5, "Ramazan Bayramı 2. Gün"),
        Full(2030, 2, 6, "Ramazan Bayramı 3. Gün"),
        Half(2030, 4, 12, "Kurban Bayramı Arifesi"),
        Full(2030, 4, 13, "Kurban Bayramı 1. Gün"),
        Full(2030, 4, 14, "Kurban Bayramı 2. Gün"),
        Full(2030, 4, 15, "Kurban Bayramı 3. Gün"),
        Full(2030, 4, 16, "Kurban Bayramı 4. Gün"),
        Full(2030, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2030, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2030, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2030, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2030, 8, 30, "Zafer Bayramı"),
        Half(2030, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2030, 10, 29, "Cumhuriyet Bayramı"),

        // 2031
        Full(2031, 1, 1, "Yılbaşı"),
        Half(2031, 1, 23, "Ramazan Bayramı Arifesi"),
        Full(2031, 1, 24, "Ramazan Bayramı 1. Gün"),
        Full(2031, 1, 25, "Ramazan Bayramı 2. Gün"),
        Full(2031, 1, 26, "Ramazan Bayramı 3. Gün"),
        Half(2031, 4, 1, "Kurban Bayramı Arifesi"),
        Full(2031, 4, 2, "Kurban Bayramı 1. Gün"),
        Full(2031, 4, 3, "Kurban Bayramı 2. Gün"),
        Full(2031, 4, 4, "Kurban Bayramı 3. Gün"),
        Full(2031, 4, 5, "Kurban Bayramı 4. Gün"),
        Full(2031, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2031, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2031, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2031, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2031, 8, 30, "Zafer Bayramı"),
        Half(2031, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2031, 10, 29, "Cumhuriyet Bayramı"),

        // 2032
        Full(2032, 1, 1, "Yılbaşı"),
        Half(2032, 1, 13, "Ramazan Bayramı Arifesi"),
        Full(2032, 1, 14, "Ramazan Bayramı 1. Gün"),
        Full(2032, 1, 15, "Ramazan Bayramı 2. Gün"),
        Full(2032, 1, 16, "Ramazan Bayramı 3. Gün"),
        Half(2032, 3, 21, "Kurban Bayramı Arifesi"),
        Full(2032, 3, 22, "Kurban Bayramı 1. Gün"),
        Full(2032, 3, 23, "Kurban Bayramı 2. Gün"),
        Full(2032, 3, 24, "Kurban Bayramı 3. Gün"),
        Full(2032, 3, 25, "Kurban Bayramı 4. Gün"),
        Full(2032, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2032, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2032, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2032, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2032, 8, 30, "Zafer Bayramı"),
        Half(2032, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2032, 10, 29, "Cumhuriyet Bayramı"),

        // 2033
        Full(2033, 1, 1, "Yılbaşı / Ramazan Bayramı Arifesi"),
        Full(2033, 1, 2, "Ramazan Bayramı 1. Gün"),
        Full(2033, 1, 3, "Ramazan Bayramı 2. Gün"),
        Full(2033, 1, 4, "Ramazan Bayramı 3. Gün"),
        Half(2033, 3, 10, "Kurban Bayramı Arifesi"),
        Full(2033, 3, 11, "Kurban Bayramı 1. Gün"),
        Full(2033, 3, 12, "Kurban Bayramı 2. Gün"),
        Full(2033, 3, 13, "Kurban Bayramı 3. Gün"),
        Full(2033, 3, 14, "Kurban Bayramı 4. Gün"),
        Full(2033, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2033, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2033, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2033, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2033, 8, 30, "Zafer Bayramı"),
        Half(2033, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2033, 10, 29, "Cumhuriyet Bayramı"),
        Half(2033, 12, 22, "Ramazan Bayramı Arifesi"),
        Full(2033, 12, 23, "Ramazan Bayramı 1. Gün"),
        Full(2033, 12, 24, "Ramazan Bayramı 2. Gün"),
        Full(2033, 12, 25, "Ramazan Bayramı 3. Gün"),

        // 2034
        Full(2034, 1, 1, "Yılbaşı"),
        Half(2034, 2, 28, "Kurban Bayramı Arifesi"),
        Full(2034, 3, 1, "Kurban Bayramı 1. Gün"),
        Full(2034, 3, 2, "Kurban Bayramı 2. Gün"),
        Full(2034, 3, 3, "Kurban Bayramı 3. Gün"),
        Full(2034, 3, 4, "Kurban Bayramı 4. Gün"),
        Full(2034, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2034, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2034, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2034, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2034, 8, 30, "Zafer Bayramı"),
        Half(2034, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2034, 10, 29, "Cumhuriyet Bayramı"),
        Half(2034, 12, 11, "Ramazan Bayramı Arifesi"),
        Full(2034, 12, 12, "Ramazan Bayramı 1. Gün"),
        Full(2034, 12, 13, "Ramazan Bayramı 2. Gün"),
        Full(2034, 12, 14, "Ramazan Bayramı 3. Gün"),

        // 2035
        Full(2035, 1, 1, "Yılbaşı"),
        Half(2035, 2, 17, "Kurban Bayramı Arifesi"),
        Full(2035, 2, 18, "Kurban Bayramı 1. Gün"),
        Full(2035, 2, 19, "Kurban Bayramı 2. Gün"),
        Full(2035, 2, 20, "Kurban Bayramı 3. Gün"),
        Full(2035, 2, 21, "Kurban Bayramı 4. Gün"),
        Full(2035, 4, 23, "Ulusal Egemenlik ve Çocuk Bayramı"),
        Full(2035, 5, 1, "Emek ve Dayanışma Günü"),
        Full(2035, 5, 19, "Atatürk'ü Anma, Gençlik ve Spor Bayramı"),
        Full(2035, 7, 15, "Demokrasi ve Milli Birlik Günü"),
        Full(2035, 8, 30, "Zafer Bayramı"),
        Half(2035, 10, 28, "Cumhuriyet Bayramı Arifesi"),
        Full(2035, 10, 29, "Cumhuriyet Bayramı"),
        Half(2035, 11, 30, "Ramazan Bayramı Arifesi"),
        Full(2035, 12, 1, "Ramazan Bayramı 1. Gün"),
        Full(2035, 12, 2, "Ramazan Bayramı 2. Gün"),
        Full(2035, 12, 3, "Ramazan Bayramı 3. Gün"),
    ];

    private static readonly HashSet<DateOnly> Dates = [.. All.Select(h => h.Date)];

    /// <summary>Gets the catalog entries in date order.</summary>
    public static IReadOnlyList<CatalogHoliday> Entries => All;

    /// <summary>Returns whether the catalog has a holiday on the date.</summary>
    /// <param name="date">The date to look up.</param>
    /// <returns>True when the date is an official holiday in the catalog.</returns>
    public static bool Contains(DateOnly date) => Dates.Contains(date);

    private static CatalogHoliday Full(int year, int month, int day, string name) =>
        new(new DateOnly(year, month, day), name, IsHalfDay: false);

    private static CatalogHoliday Half(int year, int month, int day, string name) =>
        new(new DateOnly(year, month, day), name, IsHalfDay: true);
}
