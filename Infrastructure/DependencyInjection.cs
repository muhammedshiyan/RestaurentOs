using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantOS.Application.Products;
using RestaurantOS.Application.Settings;
using RestaurantOS.Data;
using RestaurantOS.Views;
using RestaurantOS.Presentation.ViewModels;

namespace RestaurantOS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRestaurantOS(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = Environment.GetEnvironmentVariable("RESTAURANTOS_SQL_CONNECTION")
            ?? configuration.GetConnectionString("RestaurantOS")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=RestaurantOSDesktop;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        services.AddDbContextFactory<RestaurantDbContext>(options =>
            options.UseSqlServer(connection, sql => sql.EnableRetryOnFailure(3)));

        services.AddSingleton<ProductService>();
        services.AddTransient<ProductManagementViewModel>();
        services.AddSingleton<RestaurantSettingsService>();
        services.AddTransient<MainWindow>();
        services.AddTransient<ProductManagementWindow>();
        services.AddTransient<RestaurantSettingsWindow>();
        services.AddSingleton<DatabaseInitializer>();
        return services;
    }
}
