<<<<<<< HEAD
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RestaurantOS.Infrastructure.Logging;
using RestaurantOS.Data;
using RestaurantOS.Infrastructure;

namespace RestaurantOS;

public partial class App : System.Windows.Application
{
    private IHost? _host;
    public static IServiceProvider Services => ((App)Current)._host?.Services
        ?? throw new InvalidOperationException("Application services are not initialized.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureLogging(logging => { logging.ClearProviders(); logging.AddFileLogger(); })
                .ConfigureServices((context, services) => services.AddRestaurantOS(context.Configuration))
                .Build();
            await _host.StartAsync();
            await Services.GetRequiredService<DatabaseInitializer>().InitializeAsync();
            var window = Services.GetRequiredService<MainWindow>();
=======
﻿using System;
using System.IO;
using System.Windows;
using RestaurantOS.Data;

namespace RestaurantOS;

<<<<<<< HEAD
public partial class App : Application
=======
public partial class App : System.Windows.Application
>>>>>>> 3a1f0a2 (feat(products): implement menu and product management module)
{
    private async void Application_Startup(object sender, StartupEventArgs e)
    {
        try
        {
            await using var db = new RestaurantDbContext();

            await db.Database.EnsureCreatedAsync();

            await SeedData.EnsureSeededAsync(db);

            var window = new MainWindow();
>>>>>>> origin/main
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
<<<<<<< HEAD
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestaurantOS", "Logs");
            Directory.CreateDirectory(folder);
            var logPath = Path.Combine(folder, "startup-error.log");
            await File.WriteAllTextAsync(logPath, ex.ToString());
            MessageBox.Show($"RestaurantOS could not start.\n\n{ex.Message}\n\nFull details: {logPath}", "Startup error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null) { using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)); await _host.StopAsync(timeout.Token); _host.Dispose(); }
        base.OnExit(e);
    }
=======
            string logFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "RestaurantOS",
                "Logs"
            );

            Directory.CreateDirectory(logFolder);

            string logPath = Path.Combine(logFolder, "database-error.log");

            File.WriteAllText(logPath, ex.ToString());

            MessageBox.Show(
                ex.ToString() + Environment.NewLine +
                Environment.NewLine +
                "Full error log: " + logPath,
                "RestaurantOS Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );

            Shutdown(1);
        }
    }
>>>>>>> origin/main
}
