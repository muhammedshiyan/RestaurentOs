# EF Core migrations and legacy database adoption

RestaurantOS now uses EF Core migrations. The first migration creates the legacy Products/Sales/SaleItems schema for fresh installations. The second migration adds RestaurantSettings and AppSettings.

## Existing installations

Previous builds used `EnsureCreatedAsync`. On startup, `DatabaseInitializer` checks for the three known legacy tables and, only when they all exist and `__EFMigrationsHistory` does not, records the initial schema migration as a baseline. It does not drop or recreate tables. The next migration then adds settings tables.

Back up the database before upgrading. The baseline adoption is intentionally limited to the known RestaurantOS legacy schema; if your database has been manually modified, stop and inspect it before upgrading.

## Fresh database

Startup calls `MigrateAsync`; migrations create the database and all tables. `EnsureCreated` is not used.

## Add a future migration (Developer PowerShell)

```powershell
dotnet tool restore
dotnet ef migrations list
dotnet ef migrations add DescriptiveMigrationName
dotnet ef database update
```

Use migrations for schema changes. Do not use `EnsureCreated` in future code.
