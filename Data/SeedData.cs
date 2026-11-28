
using Microsoft.EntityFrameworkCore;
using RestaurantOS.Models;

namespace RestaurantOS.Data;

public static class SeedData
{
    public static async Task EnsureSeededAsync(RestaurantDbContext db)
    {
        var products = new[]
        {
            new Product { Name="Classic Margherita", Category="Pizza", Description="Fresh mozzarella, ripe tomatoes and basil", Price=12.99m, Emoji="🍕" },
            new Product { Name="Pepperoni Supreme", Category="Pizza", Description="Crispy pepperoni and gooey cheese", Price=14.49m, Emoji="🍕" },
            new Product { Name="Four Cheese Melt", Category="Pizza", Description="Mozzarella, cheddar, parmesan and provolone", Price=15.99m, Emoji="🧀" },
            new Product { Name="Hawaiian Pizza", Category="Pizza", Description="Pineapple, peppers and mushrooms", Price=13.99m, Emoji="🍍" },
            new Product { Name="Buffalo Chicken Pizza", Category="Pizza", Description="Chicken, mozzarella and buffalo sauce", Price=14.29m, Emoji="🍗" },
            new Product { Name="Spicy Buffalo Blaze", Category="Pizza", Description="Spicy chicken, jalapeño and creamy ranch", Price=15.49m, Emoji="🌶️" },
            new Product { Name="Cappuccino", Category="Hot drinks", Description="Espresso with steamed milk foam", Price=4.50m, Emoji="☕" },
            new Product { Name="Caramel Latte", Category="Hot drinks", Description="Espresso, milk and caramel", Price=5.25m, Emoji="☕" },
            new Product { Name="Iced Lemon Tea", Category="Cold drinks", Description="Fresh brewed tea with lemon", Price=3.75m, Emoji="🥤" },
            new Product { Name="Chocolate Brownie", Category="Dessert", Description="Warm chocolate brownie", Price=6.25m, Emoji="🍫" },
            new Product { Name="Classic Beef Burger", Category="Burgers", Description="Grilled patty, lettuce and house sauce", Price=11.99m, Emoji="🍔" },
            new Product { Name="Crispy Chicken Burger", Category="Burgers", Description="Crispy chicken with fresh slaw", Price=10.99m, Emoji="🍔" }
        };

        foreach (var product in products)
        {
            bool exists = await db.Products.AnyAsync(
                p => p.Name == product.Name
            );

            if (!exists)
            {
                db.Products.Add(product);
            }
        }

        await db.SaveChangesAsync();
    }
}
