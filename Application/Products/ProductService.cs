using Microsoft.EntityFrameworkCore;
using RestaurantOS.Data;
using RestaurantOS.Models;

namespace RestaurantOS.Application.Products;

<<<<<<< HEAD
/// <summary>Product use cases. A fresh DbContext is created per operation.</summary>
public sealed class ProductService(IDbContextFactory<RestaurantDbContext> contextFactory)
{
    public async Task<IReadOnlyList<Product>> GetAsync(string? search = null, bool includeUnavailable = true, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
=======
/// <summary>Application service for menu product maintenance. Each operation owns its DbContext.</summary>
public sealed class ProductService
{
    public async Task<IReadOnlyList<Product>> GetAsync(string? search = null, bool includeUnavailable = true, CancellationToken cancellationToken = default)
    {
        await using var db = new RestaurantDbContext();
>>>>>>> origin/main
        IQueryable<Product> query = db.Products.AsNoTracking();
        if (!includeUnavailable) query = query.Where(p => p.IsAvailable);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Category.Contains(term));
        }
        return await query.OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync(cancellationToken);
    }

    public async Task<Product> SaveAsync(Product input, CancellationToken cancellationToken = default)
    {
        Validate(input);
<<<<<<< HEAD
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var name = input.Name.Trim();
        var duplicate = await db.Products.AnyAsync(p => p.Id != input.Id && p.Name == name, cancellationToken);
        if (duplicate) throw new InvalidOperationException($"A product named '{name}' already exists.");
        Product entity;
        if (input.Id == 0) { entity = new Product(); db.Products.Add(entity); }
        else entity = await db.Products.SingleOrDefaultAsync(p => p.Id == input.Id, cancellationToken)
            ?? throw new InvalidOperationException("The product no longer exists. Refresh the list and try again.");
        entity.Name = name; entity.Category = input.Category.Trim(); entity.Description = input.Description.Trim();
=======
        await using var db = new RestaurantDbContext();
        var duplicate = await db.Products.AnyAsync(p => p.Id != input.Id && p.Name == input.Name, cancellationToken);
        if (duplicate) throw new InvalidOperationException($"A product named '{input.Name}' already exists.");

        Product entity;
        if (input.Id == 0)
        {
            entity = new Product();
            db.Products.Add(entity);
        }
        else
        {
            entity = await db.Products.SingleOrDefaultAsync(p => p.Id == input.Id, cancellationToken)
                ?? throw new InvalidOperationException("The product no longer exists. Refresh the list and try again.");
        }

        entity.Name = input.Name.Trim();
        entity.Category = input.Category.Trim();
        entity.Description = input.Description.Trim();
>>>>>>> origin/main
        entity.Price = decimal.Round(input.Price, 2, MidpointRounding.AwayFromZero);
        entity.Emoji = string.IsNullOrWhiteSpace(input.Emoji) ? "🍽️" : input.Emoji.Trim();
        entity.IsAvailable = input.IsAvailable;
        await db.SaveChangesAsync(cancellationToken);
        return entity;
    }

<<<<<<< HEAD
    public async Task DeactivateAsync(int productId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entity = await db.Products.SingleOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw new InvalidOperationException("The product was not found.");
        entity.IsAvailable = false; await db.SaveChangesAsync(cancellationToken);
=======
    /// <summary>Deactivates instead of deleting to preserve historical sale references.</summary>
    public async Task DeactivateAsync(int productId, CancellationToken cancellationToken = default)
    {
        await using var db = new RestaurantDbContext();
        var entity = await db.Products.SingleOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw new InvalidOperationException("The product was not found.");
        entity.IsAvailable = false;
        await db.SaveChangesAsync(cancellationToken);
>>>>>>> origin/main
    }

    private static void Validate(Product product)
    {
<<<<<<< HEAD
        if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Trim().Length > 120) throw new ArgumentException("Product name is required and must be 120 characters or fewer.");
        if (string.IsNullOrWhiteSpace(product.Category) || product.Category.Trim().Length > 60) throw new ArgumentException("Category is required and must be 60 characters or fewer.");
        if (product.Description?.Length > 500) throw new ArgumentException("Description must be 500 characters or fewer.");
        if (product.Price < 0 || product.Price > 99999999.99m) throw new ArgumentException("Price must be between ₹0.00 and ₹99,999,999.99.");
=======
        if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Trim().Length > 120)
            throw new ArgumentException("Product name is required and must be 120 characters or fewer.");
        if (string.IsNullOrWhiteSpace(product.Category) || product.Category.Trim().Length > 60)
            throw new ArgumentException("Category is required and must be 60 characters or fewer.");
        if (product.Description?.Length > 500)
            throw new ArgumentException("Description must be 500 characters or fewer.");
        if (product.Price < 0 || product.Price > 99999999.99m)
            throw new ArgumentException("Price must be between ₹0.00 and ₹99,999,999.99.");
>>>>>>> origin/main
    }
}
