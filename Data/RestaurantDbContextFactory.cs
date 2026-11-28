using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RestaurantOS.Data;

/// <summary>Allows dotnet-ef to create the context without launching the WPF application.</summary>
public sealed class RestaurantDbContextFactory : IDesignTimeDbContextFactory<RestaurantDbContext>
{
    public RestaurantDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("RESTAURANTOS_SQL_CONNECTION")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=RestaurantOSDesktop;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        var options = new DbContextOptionsBuilder<RestaurantDbContext>()
            .UseSqlServer(connection)
            .Options;
        return new RestaurantDbContext(options);
    }
}
