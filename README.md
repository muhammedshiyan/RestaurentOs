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

```powershell
dotnet restore
dotnet build -c Debug
dotnet run
```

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
