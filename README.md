<<<<<<< HEAD
# RestaurantOS

Windows desktop restaurant POS and management application.

## Technology
- .NET 10 WPF
- Entity Framework Core 10
- SQL Server LocalDB by default
- Generic Host and Microsoft dependency injection
- INR (₹), Asia/Kolkata default settings

## Run

Install the .NET 10 SDK and SQL Server LocalDB, then run from this folder:
=======
<<<<<<< HEAD
# RestaurentOs
restaurent pos
=======
# RestaurantOS

RestaurantOS is a Windows desktop restaurant POS and management application built with WPF, .NET 10, Entity Framework Core and SQL Server LocalDB.

## Configuration

- Single restaurant
- Default currency: INR (₹)
- Database: SQL Server LocalDB by default
- Override the SQL connection using `RESTAURANTOS_SQL_CONNECTION`

## Run on Windows

Install the .NET 10 SDK and SQL Server LocalDB, then run:
>>>>>>> origin/main

```powershell
dotnet restore
dotnet build -c Debug
dotnet run
```

<<<<<<< HEAD
The application stores its default database in `(localdb)\MSSQLLocalDB`, database `RestaurantOSDesktop`. Set `RESTAURANTOS_SQL_CONNECTION` to override the connection string.

## Database upgrades

Database schema is managed with EF Core migrations. Back up your database before upgrading. Existing databases created by earlier RestaurantOS versions are adopted as the initial migration baseline only when the known Products, Sales and SaleItems tables exist and migration history is absent. Startup then applies pending migrations. No automatic drop/recreate is performed.

See `Database/Migrations/README.md`.

## Modules delivered
- Module 01: Menu and product management.
- Module 02: Application foundation – Generic Host, dependency injection, EF context factory, logging and MVVM primitives.
- Module 03: EF Core migrations and single-restaurant settings (INR).

## Known scope limitations
The application is still under development. Authentication, employee permissions, full MVVM conversion of the POS screen, orders/payments redesign, inventory, purchasing, kitchen display, reservations, and production backup/restore are not yet implemented.
=======
Or use `RUN-RESTAURANTOS.bat`.

## Current functionality

- POS product catalogue with local product photographs
- Cart, order type, tax calculation and checkout persistence
- Basic receipt printing
- Menu & Product Management: search, create, edit, availability and safe deactivation
- INR currency formatting

## Development status

This is an incrementally developed modular monolith. Not all restaurant modules are implemented yet. See [docs/IMPLEMENTATION-ROADMAP.md](docs/IMPLEMENTATION-ROADMAP.md) and [docs/MODULE-01-MENU-MANAGEMENT.md](docs/MODULE-01-MENU-MANAGEMENT.md).

## Data safety

The current database startup uses `EnsureCreatedAsync()` from the original application. It is not a schema migration mechanism. Do not assume it upgrades existing databases. Database migrations and a safe upgrade path are planned before adding normalized tables or changing existing schema.
>>>>>>> 3a1f0a2 (feat(products): implement menu and product management module)
>>>>>>> origin/main
