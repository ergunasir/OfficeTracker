# OfficeTracker

[![CI](https://github.com/ergunasir/OfficeTracker/actions/workflows/ci.yml/badge.svg)](https://github.com/ergunasir/OfficeTracker/actions/workflows/ci.yml)

A small personal app for planning and tracking office days under a hybrid work policy
(for example, "35% of the month's working days in the office").

## Stack

- .NET 10 (LTS), Blazor Server
- PostgreSQL 18 in its own container; application data never lives inside the app image
- EF Core 10 with Npgsql
- StyleCop.Analyzers and `.editorconfig`, enforced at build time (warnings are errors)

## Run

```bash
cp .env.example .env   # then set POSTGRES_PASSWORD
docker compose up -d --build
```

- App: <http://office.localhost> (port 80, bound to loopback only; `*.localhost` resolves to this machine).
  The app has no login, so it is not reachable from other devices. `AllowedHosts` in `appsettings.json`
  lists the accepted host names.
- Health: <http://office.localhost/health>
- Database: `127.0.0.1:5434` (loopback only), data in the `officetracker-pgdata` volume

## Local development

```bash
docker compose up -d db
dotnet run --project src/OfficeTracker
```

`appsettings.Development.json` points to the database on `localhost:5434`.
Override the password with `dotnet user-secrets` if yours differs from the default.

## Tests

```bash
dotnet test
```

xUnit v3 on Microsoft.Testing.Platform (opted in via `global.json`).

GitHub Actions (`.github/workflows/ci.yml`) runs on every pull request to `main` and again after it merges:
Release build (warnings are errors), tests, a check that no EF migration is missing, and a Docker image build.
`main` accepts changes only through pull requests that pass these checks and the `user-story` check
(`.github/workflows/user-story.yml`); see [CONTRIBUTING.md](CONTRIBUTING.md).

## How the target is calculated

```text
working days = weekdays − public holidays   (half-day holidays count 0.5)
base days    = working days − annual leave − sick leave   (both configurable)
target       = base days × office ratio, rounded up unless the fraction is below the tolerance
```

With the defaults (35%, tolerance 0.1): 23 working days → 8.05 → **8**; 18 base days → 6.3 → **7**.
Official public holidays for 2026–2035 come from the Diyanet "Resmi Tatiller" lists, built into the app
(`HolidayCatalog`); no external holiday service is called. They are synced into the database at startup,
and your own changes on the settings page always win: edited holidays are kept as they are and removed
ones stay removed when the built-in list is updated.

Marks are only placed on weekdays from the tracking start on, and not on full-day holidays. A mark that
falls before a later tracking start, or on a holiday added afterwards, is kept but not counted; it counts
again if the start date or the holiday is changed back. Backups keep such marks and reject weekend marks.

## Languages

The UI ships in English and Turkish. The language comes from the `TR | EN` switch (stored in a
cookie), otherwise from the browser's `Accept-Language`, falling back to English.

- Strings: `src/OfficeTracker/Resources/SharedResource.resx` (English) and `SharedResource.<culture>.resx`
- Add a language: add `SharedResource.<culture>.resx`, then add the culture to `Domain/Languages.cs`
  and to `SatelliteResourceLanguages` in the project file; give the catalog names in `OfficialNames` a
  name in the new language too
- `LocalizationTests` fail when a key is missing in any language, placeholders differ, or code uses an unknown key

Holiday names are data, stored once per language (`public_holiday_names`). The built-in holidays come
with every language filled in; for your own holidays the settings page has one name field per language,
and at least one is required. A page shows the name in its language, else the English name, else the
one name there is; nothing is machine-translated. Backups (version 2) carry every name; version 1
backups, which had a single name, are still restored and their names are read as Turkish.

## Migrations

```bash
dotnet tool restore
dotnet ef migrations add <Name> -p src/OfficeTracker -o Infrastructure/Persistence/Migrations
```

Pending migrations are applied when the app starts.

## Project layout

```text
src/OfficeTracker/
  Domain/          entities and rules
  Application/     use cases (summary calculation, suggestions)
  Infrastructure/  EF Core, persistence
  Components/      Blazor UI
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Every change goes through a pull request; contributors
link an open user story issue.

## License

[MIT](LICENSE)
