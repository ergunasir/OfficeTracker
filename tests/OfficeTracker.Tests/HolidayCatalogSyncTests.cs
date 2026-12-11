using OfficeTracker.Application.Holidays;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class HolidayCatalogSyncTests
{
    private static readonly DateOnly NewYear = new(2027, 1, 1);
    private static readonly DateOnly Labour = new(2027, 5, 1);

    private static readonly CatalogHoliday[] Catalog =
    [
        new(NewYear, OfficialNames.NewYear, IsHalfDay: false),
        new(Labour, OfficialNames.Labour, IsHalfDay: false),
    ];

    [Fact]
    public void EmptyDatabase_GetsTheWholeCatalog()
    {
        var changes = HolidayCatalogSync.Apply([], Catalog);

        Assert.Equal([NewYear, Labour], changes.Added.Select(h => h.Date));
        Assert.All(changes.Added, h => Assert.True(h is { Source: HolidaySource.Catalog, IsHidden: false }));
        Assert.Empty(changes.Updated);
        Assert.Empty(changes.Removed);
    }

    [Fact]
    public void InSync_ChangesNothing()
    {
        var changes = HolidayCatalogSync.Apply([.. Catalog.Select(c => c.ToHoliday())], Catalog);

        Assert.False(changes.Any);
    }

    [Fact]
    public void UntouchedCatalogRow_GetsTheCorrection()
    {
        var row = new PublicHoliday { Date = NewYear, Names = [new("tr", "Yilbasi")], IsHalfDay = true, Source = HolidaySource.Catalog };

        var changes = HolidayCatalogSync.Apply([row, Catalog[1].ToHoliday()], Catalog);

        Assert.Same(row, Assert.Single(changes.Updated));
        Assert.False(row.IsHalfDay);
        Assert.Equal("Yılbaşı", row.NameFor("tr"));
        Assert.Equal("New Year's Day", row.NameFor("en"));
    }

    [Fact]
    public void UsersEdit_IsKept()
    {
        var row = new PublicHoliday { Date = NewYear, Names = [new("tr", "Yeni yıl")], Source = HolidaySource.User };

        var changes = HolidayCatalogSync.Apply([row, Catalog[1].ToHoliday()], Catalog);

        Assert.False(changes.Any);
        Assert.Equal("Yeni yıl", Assert.Single(row.Names).Name);
    }

    [Fact]
    public void HolidayTheUserRemoved_StaysRemoved()
    {
        var hidden = Catalog[0].ToHoliday();
        hidden.IsHidden = true;
        hidden.SetNames([new("tr", "old name")]);

        var changes = HolidayCatalogSync.Apply([hidden, Catalog[1].ToHoliday()], Catalog);

        Assert.False(changes.Any);
        Assert.True(hidden.IsHidden);
    }

    [Fact]
    public void CatalogRowWhoseDateLeftTheCatalog_IsRemoved_ButAUsersHolidayIsNot()
    {
        var dropped = new PublicHoliday { Date = new(2027, 3, 12), Names = [new("tr", "Ramazan Bayramı 4. Gün")], Source = HolidaySource.Catalog };
        var users = new PublicHoliday { Date = new(2027, 2, 1), Names = [new("tr", "Şirket tatili")], Source = HolidaySource.User };

        var changes = HolidayCatalogSync.Apply([dropped, users, .. Catalog.Select(c => c.ToHoliday())], Catalog);

        Assert.Same(dropped, Assert.Single(changes.Removed));
        Assert.Empty(changes.Added);
    }

    [Fact]
    public void Restore_ATurkishNameThatDiffersFromTheCatalog_IsTheUsers()
    {
        PublicHoliday[] restored = [new() { Date = NewYear, Names = [new("tr", "Yeni yıl")] }];

        var row = HolidayCatalogSync.ForRestore(restored, Catalog).Single(h => h.Date == NewYear);

        Assert.Equal(HolidaySource.User, row.Source);
        Assert.Equal("Yeni yıl", Assert.Single(row.Names).Name);
    }

    [Fact]
    public void Restore_MarksMatchingRowsAsCatalog_ChangedRowsAsUser_AndHidesMissingCatalogDates()
    {
        PublicHoliday[] restored =
        [
            new() { Date = NewYear, Names = [new("tr", "Yılbaşı")] },
            new() { Date = new(2027, 2, 1), Names = [new("tr", "Şirket tatili")] },
        ];

        var rows = HolidayCatalogSync.ForRestore(restored, Catalog).ToDictionary(h => h.Date);

        Assert.True(rows[NewYear] is { Source: HolidaySource.Catalog, IsHidden: false });
        Assert.Equal("New Year's Day", rows[NewYear].NameFor("en"));
        Assert.True(rows[new(2027, 2, 1)] is { Source: HolidaySource.User, IsHidden: false });
        Assert.True(rows[Labour] is { Source: HolidaySource.Catalog, IsHidden: true });
        Assert.False(HolidayCatalogSync.Apply(rows.Values, Catalog).Any);
    }
}
