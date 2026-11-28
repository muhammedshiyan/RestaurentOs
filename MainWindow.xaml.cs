using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurantOS.Application.Products;
using RestaurantOS.Application.Settings;
using RestaurantOS.Data;
using RestaurantOS.Models;
using RestaurantOS.Views;

namespace RestaurantOS;

public partial class MainWindow : Window
{
    private readonly ProductService _productService;
    private readonly IDbContextFactory<RestaurantDbContext> _dbFactory;
    private readonly IServiceProvider _services;
    private readonly RestaurantSettingsService _settingsService;
    private readonly ObservableCollection<Product> _visibleProducts = new();
    private readonly ObservableCollection<CartLine> _cart = new();
    private List<Product> _allProducts = new();
    private string _category = "All";
    private string _orderType = "Take away";
    private decimal _taxRate = 0.05m;
    private string _receiptFooter = "Thank you. Please visit again!";

    public MainWindow(ProductService productService, IDbContextFactory<RestaurantDbContext> dbFactory, IServiceProvider services, RestaurantSettingsService settingsService)
    {
        _productService = productService; _dbFactory = dbFactory; _services = services; _settingsService = settingsService;
        InitializeComponent();
        ProductsList.ItemsSource = _visibleProducts;
        CartList.ItemsSource = _cart;
        Loaded += async (_, _) => await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            var settings = await _settingsService.GetAsync();
            _taxRate = settings.DefaultTaxRate / 100m;
            _receiptFooter = settings.ReceiptFooter;
            RestaurantNameText.Text = settings.RestaurantName;
            TaxLabel.Text = $"Tax ({settings.DefaultTaxRate:0.##}%)";
            _allProducts = (await _productService.GetAsync(includeUnavailable: false)).ToList();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load products from SQL Server LocalDB.\n\n" + ex.Message, "Database error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFilter()
    {
        var search = SearchBox.Text?.Trim() ?? "";
        var filtered = _allProducts.Where(p => (_category == "All" || p.Category == _category) &&
            (search.Length == 0 || p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || p.Category.Contains(search, StringComparison.OrdinalIgnoreCase)));
        _visibleProducts.Clear();
        foreach (var product in filtered) _visibleProducts.Add(product);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void Category_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string category })
        {
            _category = category;
            foreach (var button in FindVisualChildren<Button>(this).Where(b => b.Tag is string tag && (tag == "All" || tag is "Pizza" or "Hot drinks" or "Cold drinks" or "Dessert" or "Burgers")))
            {
                var active = Equals(button.Tag, category);
                button.Background = active ? new SolidColorBrush(Color.FromRgb(242, 106, 0)) : new SolidColorBrush(Color.FromRgb(57, 57, 55));
                button.Foreground = Brushes.White;
            }
            ApplyFilter();
        }
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is T typed) yield return typed;
            foreach (var descendant in FindVisualChildren<T>(child)) yield return descendant;
        }
    }

    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Product product }) return;
        var existing = _cart.FirstOrDefault(x => x.Product.Id == product.Id);
        if (existing is null) _cart.Add(new CartLine(product)); else existing.Quantity++;
        RefreshTotals();
    }

    private void Increase_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: CartLine line }) line.Quantity++;
        RefreshTotals();
    }

    private void Decrease_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: CartLine line }) return;
        if (line.Quantity <= 1) _cart.Remove(line); else line.Quantity--;
        RefreshTotals();
    }

    private void ClearCart_Click(object sender, RoutedEventArgs e)
    {
        _cart.Clear();
        RefreshTotals();
    }

    private void OrderType_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string type }) return;
        _orderType = type;
        if (sender is Button clicked && clicked.Parent is Grid grid)
        {
            foreach (var button in grid.Children.OfType<Button>())
            {
                button.Background = button.Tag?.ToString() == type ? new SolidColorBrush(Color.FromRgb(80, 80, 77)) : Brushes.Transparent;
                button.Foreground = Brushes.White;
            }
        }
    }

    private decimal Subtotal => _cart.Sum(x => x.LineTotal);
    private decimal Tax => Math.Round(Subtotal * _taxRate, 2, MidpointRounding.AwayFromZero);
    private decimal Total => Subtotal + Tax;

    private void RefreshTotals()
    {
        var culture = System.Globalization.CultureInfo.GetCultureInfo("en-IN");
        SubtotalText.Text = Subtotal.ToString("C2", culture);
        TaxText.Text = Tax.ToString("C2", culture);
        TotalText.Text = Total.ToString("C2", culture);
    }

    private async void Checkout_Click(object sender, RoutedEventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Add at least one product before proceeding.", "Empty order", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var confirmation = MessageBox.Show($"Complete this {_orderType.ToLowerInvariant()} order?\n\nSubtotal: {Subtotal.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}\nTax (5%): {Tax.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}\nTotal: {Total.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}",
            "Confirm payment", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirmation != MessageBoxResult.Yes) return;

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var sale = new Sale
            {
                OrderType = _orderType,
                CreatedAt = DateTime.Now,
                Subtotal = Subtotal,
                Tax = Tax,
                Total = Total,
                PaymentMethod = "Cash",
                Items = _cart.Select(x => new SaleItem
                {
                    ProductId = x.Product.Id,
                    ProductName = x.Product.Name,
                    UnitPrice = x.Product.Price,
                    Quantity = x.Quantity,
                    LineTotal = x.LineTotal
                }).ToList()
            };
            db.Sales.Add(sale);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            MessageBox.Show($"Sale #{sale.Id} saved successfully.\nTotal paid: {sale.Total.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}", "Payment completed", MessageBoxButton.OK, MessageBoxImage.Information);
            _cart.Clear();
            RefreshTotals();
        }
        catch (Exception ex)
        {
            MessageBox.Show("The sale could not be saved. No successful payment has been recorded.\n\n" + ex.Message, "Checkout failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Print_Click(object sender, RoutedEventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("There are no items to print.", "Receipt", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dialog = new PrintDialog();
        if (dialog.ShowDialog() != true) return;
        var document = new FlowDocument { PagePadding = new Thickness(30), FontFamily = new FontFamily("Segoe UI"), FontSize = 12 };
        document.Blocks.Add(new Paragraph(new Run("RESTAURANTOS")) { FontSize = 20, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center });
        document.Blocks.Add(new Paragraph(new Run($"{DateTime.Now:g}  |  {_orderType}")) { TextAlignment = TextAlignment.Center });
        document.Blocks.Add(new Paragraph(new Run("----------------------------------------")));
        foreach (var line in _cart) document.Blocks.Add(new Paragraph(new Run($"{line.Quantity} x {line.Product.Name}    {line.LineTotal.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}")));
        document.Blocks.Add(new Paragraph(new Run($"Subtotal: {Subtotal.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}\nTax: {Tax.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}\nTOTAL: {Total.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}")) { FontWeight = FontWeights.Bold });
        document.Blocks.Add(new Paragraph(new Run(_receiptFooter)) { TextAlignment = TextAlignment.Center });
        document.PageWidth = 300;
        document.PageHeight = 700;
        dialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, "RestaurantOS receipt");
    }

    private void ProductsNav_Click(object sender, RoutedEventArgs e)
    {
        var window = _services.GetRequiredService<ProductManagementWindow>();
        window.Owner = this;
        window.ShowDialog();
        _ = LoadProductsAsync();
    }
    private void InventoryNav_Click(object sender, RoutedEventArgs e) => ShowModule("Inventory", "Inventory management module. Stock ledger, purchase receiving and low-stock alerts are planned for the next implementation phase.");
    private async void SalesNav_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var count = await db.Sales.CountAsync();
            var today = await db.Sales.Where(s => s.CreatedAt.Date == DateTime.Today).SumAsync(s => (decimal?)s.Total) ?? 0m;
            ShowModule("Sales", $"Saved sales: {count}\nToday's revenue: {today.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}\n\nSales are stored in the local SQL Server database.");
        }
        catch (Exception ex) { ShowModule("Sales", "Unable to load sales: " + ex.Message); }
    }
    private async void ReportsNav_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var count = await db.Sales.CountAsync(s => s.CreatedAt.Date == DateTime.Today);
            var revenue = await db.Sales.Where(s => s.CreatedAt.Date == DateTime.Today).SumAsync(s => (decimal?)s.Total) ?? 0m;
            ShowModule("Reports", $"TODAY'S SUMMARY\n\nCompleted bills: {count}\nGross sales: {revenue.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))}\n\nDetailed date-range reporting and exports are not included in this initial build.");
        }
        catch (Exception ex) { ShowModule("Reports", "Unable to load report: " + ex.Message); }
    }
    private void SettingsNav_Click(object sender, RoutedEventArgs e)
    {
        var window = _services.GetRequiredService<RestaurantSettingsWindow>();
        window.Owner = this;
        window.ShowDialog();
    }
    private void Filter_Click(object sender, RoutedEventArgs e) { _category = "All"; SearchBox.Clear(); ApplyFilter(); }
    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private void ShowModule(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }
}

public sealed class CartLine : INotifyPropertyChanged
{
    private int _quantity = 1;
    public Product Product { get; }
    public int Quantity { get => _quantity; set { _quantity = Math.Max(1, value); OnPropertyChanged(); OnPropertyChanged(nameof(LineTotal)); } }
    public decimal LineTotal => Product.Price * Quantity;
    public CartLine(Product product) => Product = product;
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
