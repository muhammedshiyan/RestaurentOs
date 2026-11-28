# Module 01 — Menu & Product Management

## Delivered in this increment

- Product list with search by product name/category.
- Optional inclusion of unavailable products.
- Create and edit product workflow.
- Required name/category, length, and INR price validation in the application service.
- Duplicate product-name prevention.
- Product deactivation (soft disable) instead of physical deletion, preserving historical sale-item references.
- Refresh of the POS catalogue after the management window closes.
- INR formatting for POS totals and product prices.

## Data compatibility

This module deliberately uses the existing `Products` table and existing `Product` entity fields. It does not drop, rename, or recreate the current database. Existing sales and sale items remain untouched.

## Run

From the project folder on Windows with .NET 10 SDK installed:

```powershell
dotnet restore
dotnet build -c Debug
dotnet run
```

Open **Products** in the left navigation to manage menu products.

## Current limitations

- Categories are stored in the existing `Products.Category` string column; a normalized category table is a later migration.
- Product image selection/upload is not included in this increment; current name-based image mapping remains.
- Currency display is INR, but existing seeded numeric product prices are not automatically converted. Review and update menu prices to your actual INR price list.
- This environment does not have the Windows .NET SDK/WPF build toolchain, so this increment has not been compiled or run here. Build and verify on Windows before merging to the production branch.
