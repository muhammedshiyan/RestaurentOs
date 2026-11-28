# Module 02 – Application foundation

Implemented in this increment:
- Generic Host lifecycle in WPF startup/shutdown.
- Microsoft DI registrations for windows, services and EF Core context factory.
- ProductService now receives `IDbContextFactory<RestaurantDbContext>` instead of constructing its own context.
- MainWindow receives its services through constructor injection; checkout and sales queries use the injected context factory.
- ProductManagementWindow receives ProductService through DI.
- Structured Microsoft.Extensions.Logging pipeline plus a local rolling-by-append log at `%LOCALAPPDATA%\RestaurantOS\Logs\application.log`.
- MVVM primitives (`ObservableObject`, `RelayCommand`, `AsyncRelayCommand`) and a product catalogue view model foundation.

Note: existing POS event handlers remain in code-behind in this increment. The architecture is DI/MVVM-ready; the full POS screen binding migration is a separate refactoring task and is not represented as complete.
