# Module 03 – Database migrations and restaurant settings

Implemented:
- EF Core 10 migration-based database initialization.
- Initial schema migration for Products, Sales and SaleItems.
- Second migration for RestaurantSettings and AppSettings.
- Safe baseline adoption for known legacy EnsureCreated databases, without dropping existing tables.
- Single-restaurant settings service and editable settings window.
- Default currency INR (₹), timezone Asia/Kolkata, default tax rate 5%.
- Validation for restaurant name, email, GSTIN format, field lengths and tax percentage.

The currency and timezone are fixed to INR and Asia/Kolkata in this increment. Tax rate is configurable. GST treatment should be reviewed with the restaurant's accountant before production use.
