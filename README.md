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

```powershell
dotnet restore
dotnet build -c Debug
dotnet run
```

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
