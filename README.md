# Sarasavi Library Management System

A .NET 8 WPF desktop application for librarians to manage members, bibliographic titles, physical copies, loans, returns, reservations, and catalogue inquiries. The application uses MVVM, Entity Framework Core, and SQLite.

## Implemented features

- Dashboard backed by live database counts.
- Member search, registration, editing, activation, and deactivation with unique user-number and NIC enforcement.
- Book-title registration and editing, multiple authors, classification-based book numbers, and up to ten automatically numbered copies.
- Atomic multi-copy loans with active-member, availability, reference-only, overdue, duplicate-copy, and five-loan validation.
- Accession-based returns with condition recording and FIFO reservation allocation.
- Reservation creation, filtering, cancellation, held-copy reassignment, ready-for-pickup display, and fulfilment history.
- Database-side catalogue search by accession number, book number, title, or author, with detailed copy/borrower/hold status.
- SQLite migrations applied at startup and deterministic integration tests using `TimeProvider`.

## Prerequisites

- Windows 10 or later.
- Visual Studio 2022 17.8 or later with the **.NET desktop development** workload, or a newer Visual Studio version that supports .NET 8.
- .NET 8 SDK. The repository can also be built by a newer SDK when .NET 8 targeting packs are available.

## Open and run in Visual Studio

1. Open `Sarasavi.Library.sln`.
2. Restore NuGet packages when prompted.
3. In Solution Explorer, right-click `Sarasavi.Library.Desktop` and choose **Set as Startup Project**.
4. Press `F5` to run with the debugger.

Command-line equivalents:

```powershell
dotnet tool restore
dotnet restore Sarasavi.Library.sln
dotnet build Sarasavi.Library.sln --configuration Release
dotnet test Sarasavi.Library.sln --configuration Release
dotnet run --project src/Sarasavi.Library.Desktop/Sarasavi.Library.Desktop.csproj
```

## Database and migrations

The application stores its database outside the repository:

```text
%LocalAppData%\SarasaviLibrary\sarasavi-library.db
```

`appsettings.json` controls the database file name. Pending migrations are applied safely during startup. To add a migration after changing the model:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef migrations add MigrationName --project src/Sarasavi.Library.Infrastructure --startup-project src/Sarasavi.Library.Infrastructure
```

To reset development data, close the application and delete `%LocalAppData%\SarasaviLibrary\sarasavi-library.db` plus any adjacent `-shm` and `-wal` files. The next launch recreates the schema through migrations. This permanently removes local development data.

## Solution structure

- `src/Sarasavi.Library.Domain` — entities and enumerations.
- `src/Sarasavi.Library.Application` — use-case contracts, DTOs, validation results, and service boundary.
- `src/Sarasavi.Library.Infrastructure` — EF Core context, SQLite persistence, migrations, and transactional workflows.
- `src/Sarasavi.Library.Desktop` — WPF views, view models, navigation, dependency injection, and startup.
- `tests/Sarasavi.Library.Tests` — SQLite integration and business-rule tests.
- `docs` — architecture, traceability, and test documentation.

## Main rules

Book numbers use one classification letter and a per-classification four-digit sequence. Copies use the book number plus a two-digit copy number and titles cannot exceed ten copies. Members may hold at most five active loans, cannot borrow while overdue, and receive a fourteen-day loan period. Reference copies never circulate. Usable returns are assigned to the oldest pending reservation; damaged and lost copies remain unavailable.

## Known limitations and troubleshooting

This is a single-user desktop system without authentication, fines, email, or SMS because those requirements are outside the assignment. Reservation collection records fulfilment; a librarian starts any subsequent circulation through the Loans screen.

If startup reports a database error, confirm `%LocalAppData%\SarasaviLibrary` is writable. For a disposable development database, use the reset procedure above. If package restore fails, verify access to `https://api.nuget.org` and restore again. If XAML design-time loading fails, build the full solution once and reopen the designer.
