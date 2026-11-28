namespace RestaurantOS.Models;

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string Emoji { get; set; } = "🍽️";
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string ImagePath
    {
        get
        {
            var imageFile = Name switch
            {
                "Classic Beef Burger" => "classic-beef-burger.jpg",
                "Crispy Chicken Burger" => "crispy-chicken-burger.jpg",
                "Classic Margherita" => "classic-margherita.jpg",
                "Pepperoni Supreme" => "pepperoni-supreme.jpg",
                "Four Cheese Melt" => "four-cheese-pizza.jpg",
                "Hawaiian Pizza" => "hawaiian-pizza.jpg",
                "Cappuccino" => "cappuccino.jpg",
                "Caramel Latte" => "caramel-latte.jpg",
                "Iced Lemon Tea" => "iced-lemon-tea.jpg",
                "Chocolate Brownie" => "chocolate-brownie.jpg",
                _ => "grilled-chicken-sandwich.jpg"
            };

            return System.IO.Path.Combine(
                AppContext.BaseDirectory,
                "Assets",
                "Products",
                imageFile
            );
        }
    }
}

public sealed class Sale
{
    public long Id { get; set; }
    public string OrderType { get; set; } = "Take away";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}

public sealed class SaleItem
{
    public long Id { get; set; }
    public long SaleId { get; set; }
    public Sale? Sale { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

