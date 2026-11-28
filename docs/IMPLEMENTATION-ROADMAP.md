<<<<<<< HEAD
# RestaurantOS implementation roadmap

| # | Module | Status |
|---|---|---|
| 01 | Menu & Product Management | Implemented in source; Windows build verification required |
| 02 | MVVM, dependency injection and application foundation | Implemented foundation; full POS view-model migration remains |
| 03 | Database migrations and restaurant settings | Implemented migrations/settings source; upgrade test required on Windows |
| 04 | Customer management | Pending |
| 05 | Orders, payments and refunds | Pending |
| 06 | Tables and reservations | Pending |
| 07 | Inventory and recipes | Pending |
| 08 | Suppliers and purchasing | Pending |
| 09 | Kitchen Display System | Pending |
| 10 | Employees and permissions | Pending |
| 11 | Expenses and reports | Pending |
| 12 | Security, audit, backup and deployment hardening | Pending |

Each module delivery must include the full updated source project, database changes/migrations where needed, documentation, and a Windows build/test result or an explicit verification limitation.
=======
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
>>>>>>> origin/main
