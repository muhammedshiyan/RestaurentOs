# RestaurantOS — Monolithic Windows Desktop

A single-process WPF desktop application for a restaurant/cafe POS. The desktop application talks directly to internal application/data services; there is **no separately hosted ASP.NET Core API** and no API command window.

## Included in this starter build

- Dark charcoal POS shell with orange accent styling, category filters, product search and product cards
- Cart add/remove/quantity controls, take-away/dine-in/delivery selection, 5% tax calculation and checkout confirmation
- SQL Server LocalDB persistence for seeded products, sales and sale line items
- Basic sales count and today's revenue summary
- Receipt printing through the Windows print dialog
- One-click source launcher and self-contained Windows x64 publish script
- Inno Setup installer definition

## Requirements

- Windows 10/11 x64
- .NET 10 SDK to build from source (or use the published self-contained output)
- **SQL Server Express LocalDB** installed on the computer. LocalDB is the database engine; it is separate from the application runtime.

The default database connection is:

```text
Server=(localdb)\MSSQLLocalDB;Database=RestaurantOS;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

The app creates the `RestaurantOS` database and initial tables on first launch using EF Core `EnsureCreated`, and seeds demo products when the product table is empty. Database files are managed by SQL Server LocalDB under the user's SQL Server LocalDB data directory.

To override the connection string, set the environment variable `RESTAURANTOS_SQL_CONNECTION` before launching the app.

## Run from source

1. Extract this folder.
2. Install .NET 10 SDK and SQL Server Express LocalDB.
3. Double-click `RUN-RESTAURANTOS.bat`.

The script restores packages and runs the WPF application. It starts the LocalDB instance if needed. It does not start a web API.

## Publish a self-contained Windows executable

Run `PUBLISH-WINDOWS.bat` on a Windows x64 development machine. Output is written to `publish\`. The .NET runtime is bundled, but SQL Server LocalDB remains a separate prerequisite.

## Build an installer

1. Run `PUBLISH-WINDOWS.bat`.
2. Install Inno Setup 6 on the build machine.
3. Open `Installer\RestaurantOS.iss` in Inno Setup Compiler and compile it.
4. The setup output is written to `installer-output\`.

The installer installs the desktop executable and creates Start Menu/Desktop shortcuts. It does not install SQL Server LocalDB; install LocalDB separately on target PCs.

## Important scope and production readiness

This is a functional starter foundation, not a certified production POS. It currently includes product browsing, cart operations, sale persistence, basic sales summary and receipt printing. Inventory movements, ingredient recipes, purchase orders, employee permissions, shift/attendance, discounts, refunds, payment-terminal integration, tax jurisdiction configuration, audit log, automated backups, database migrations, automated tests, and hardened operational recovery still need implementation and validation before live commercial use.

For future schema changes, introduce EF Core migrations rather than relying on `EnsureCreated` for an existing installation. Before production, add authentication/role authorization, validated transactional workflows, backup/restore tests, printer testing, and security review.
