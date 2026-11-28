<<<<<<< HEAD
=======
﻿using System.IO;
>>>>>>> origin/main
using Microsoft.EntityFrameworkCore;
using RestaurantOS.Models;

namespace RestaurantOS.Data;

<<<<<<< HEAD
public sealed class RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : DbContext(options)
=======
public sealed class RestaurantDbContext : DbContext
>>>>>>> origin/main
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
<<<<<<< HEAD
    public DbSet<RestaurantSettings> RestaurantSettings => Set<RestaurantSettings>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Product>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(60).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.Price).HasPrecision(12, 2);
            entity.Property(x => x.Emoji).HasMaxLength(16);
            entity.HasIndex(x => new { x.Name, x.Category });
        });
        model.Entity<Sale>(entity =>
        {
            entity.Property(x => x.Subtotal).HasPrecision(12, 2);
            entity.Property(x => x.Tax).HasPrecision(12, 2);
            entity.Property(x => x.Discount).HasPrecision(12, 2);
            entity.Property(x => x.Total).HasPrecision(12, 2);
            entity.Property(x => x.OrderType).HasMaxLength(30);
            entity.Property(x => x.PaymentMethod).HasMaxLength(30);
        });
        model.Entity<SaleItem>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(12, 2);
            entity.Property(x => x.LineTotal).HasPrecision(12, 2);
            entity.Property(x => x.ProductName).HasMaxLength(120);
            entity.HasOne(x => x.Sale).WithMany(x => x.Items).HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Cascade);
        });
        model.Entity<RestaurantSettings>(entity =>
        {
            entity.ToTable("RestaurantSettings");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RestaurantName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Email).HasMaxLength(254);
            entity.Property(x => x.Gstin).HasMaxLength(15);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(x => x.CurrencySymbol).HasMaxLength(5).IsRequired();
            entity.Property(x => x.TimeZoneId).HasMaxLength(80).IsRequired();
            entity.Property(x => x.DefaultTaxRate).HasPrecision(5, 2);
            entity.Property(x => x.ReceiptFooter).HasMaxLength(300);
        });
        model.Entity<AppSetting>(entity =>
        {
            entity.ToTable("AppSettings");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Key).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Value).HasMaxLength(2000);
            entity.HasIndex(x => x.Key).IsUnique();
        });
    }
}
=======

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

>>>>>>> origin/main
