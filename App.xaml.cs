using System;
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
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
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
}
