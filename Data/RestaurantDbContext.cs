using System.IO;
using Microsoft.EntityFrameworkCore;
using RestaurantOS.Models;

namespace RestaurantOS.Data;

public sealed class RestaurantDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestaurantOS");
        Directory.CreateDirectory(folder);
        var connection = Environment.GetEnvironmentVariable("RESTAURANTOS_SQL_CONNECTION") ??
            @"Server=(localdb)\MSSQLLocalDB;Database=RestaurantOSDesktop;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        options.UseSqlServer(connection, sql => sql.EnableRetryOnFailure(3));
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>().Property(x => x.Price).HasPrecision(12, 2);
        model.Entity<Sale>().Property(x => x.Subtotal).HasPrecision(12, 2);
        model.Entity<Sale>().Property(x => x.Tax).HasPrecision(12, 2);
        model.Entity<Sale>().Property(x => x.Discount).HasPrecision(12, 2);
        model.Entity<Sale>().Property(x => x.Total).HasPrecision(12, 2);
        model.Entity<SaleItem>().Property(x => x.UnitPrice).HasPrecision(12, 2);
        model.Entity<SaleItem>().Property(x => x.LineTotal).HasPrecision(12, 2);
        model.Entity<SaleItem>().HasOne(x => x.Sale).WithMany(x => x.Items).HasForeignKey(x => x.SaleId);
        model.Entity<Product>().HasIndex(x => new { x.Name, x.Category });
    }
}

