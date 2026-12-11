namespace OfficeTracker.Application.Holidays;

/// <summary>
/// The names used in <see cref="HolidayCatalog"/>. A new name in the catalog needs an entry here with
/// every language filled in, so the catalog never stores a holiday in one language only.
/// </summary>
public static class OfficialNames
{
    public static readonly CatalogName NewYear = new("New Year's Day", "Yılbaşı");

    public static readonly CatalogName RamadanEve = new("Ramadan Feast Eve", "Ramazan Bayramı Arifesi");

    public static readonly CatalogName Ramadan1 = new("Ramadan Feast, Day 1", "Ramazan Bayramı 1. Gün");

    public static readonly CatalogName Ramadan2 = new("Ramadan Feast, Day 2", "Ramazan Bayramı 2. Gün");

    public static readonly CatalogName Ramadan3 = new("Ramadan Feast, Day 3", "Ramazan Bayramı 3. Gün");

    public static readonly CatalogName NationalSovereignty = new("National Sovereignty and Children's Day", "Ulusal Egemenlik ve Çocuk Bayramı");

    public static readonly CatalogName Labour = new("Labour and Solidarity Day", "Emek ve Dayanışma Günü");

    public static readonly CatalogName YouthAndSports = new("Commemoration of Atatürk, Youth and Sports Day", "Atatürk'ü Anma, Gençlik ve Spor Bayramı");

    public static readonly CatalogName SacrificeEve = new("Sacrifice Feast Eve", "Kurban Bayramı Arifesi");

    public static readonly CatalogName Sacrifice1 = new("Sacrifice Feast, Day 1", "Kurban Bayramı 1. Gün");

    public static readonly CatalogName Sacrifice2 = new("Sacrifice Feast, Day 2", "Kurban Bayramı 2. Gün");

    public static readonly CatalogName Sacrifice3 = new("Sacrifice Feast, Day 3", "Kurban Bayramı 3. Gün");

    public static readonly CatalogName Sacrifice4 = new("Sacrifice Feast, Day 4", "Kurban Bayramı 4. Gün");

    public static readonly CatalogName Democracy = new("Democracy and National Unity Day", "Demokrasi ve Milli Birlik Günü");

    public static readonly CatalogName Victory = new("Victory Day", "Zafer Bayramı");

    public static readonly CatalogName RepublicEve = new("Republic Day Eve", "Cumhuriyet Bayramı Arifesi");

    public static readonly CatalogName Republic = new("Republic Day", "Cumhuriyet Bayramı");
}
