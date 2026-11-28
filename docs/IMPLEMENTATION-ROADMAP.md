# RestaurantOS staged implementation roadmap

Delivery contract: every completed module increment will be delivered as a full updated source ZIP, not a partial patch. Each increment must include source, UI, persistence, validation, documentation, and build/test evidence where the available toolchain permits.

Configuration: single restaurant, INR (₹), Windows WPF desktop, .NET 10, SQL Server, EF Core, modular monolith.

| Increment | Module | Status |
|---|---|---|
| 00 | Existing POS baseline and source audit | Existing baseline |
| 01 | Menu & Product Management | Implemented in source; Windows build verification pending |
| 02 | Core application foundation (MVVM, DI, navigation, logging) | Planned |
| 03 | Database evolution (normalized categories, migrations, settings) | Planned |
| 04 | Customers and customer history | Planned |
| 05 | Orders, payments, refunds and receipt workflow | Planned |
| 06 | Tables, floor plan and reservations | Planned |
| 07 | Inventory, recipes and stock ledger | Planned |
| 08 | Suppliers and purchasing | Planned |
| 09 | Kitchen display and preparation workflow | Planned |
| 10 | Employees, authentication, roles and permissions | Planned |
| 11 | Expenses, reports and analytics | Planned |
| 12 | Audit, backup/restore, deployment hardening and release tests | Planned |

No planned module is represented as complete until its workflows are connected to the database and verified.
