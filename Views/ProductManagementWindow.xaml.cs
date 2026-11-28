using System.Windows;
using System.Windows.Controls;
using RestaurantOS.Application.Products;
using RestaurantOS.Models;

namespace RestaurantOS.Views;

public partial class ProductManagementWindow : Window
{
<<<<<<< HEAD
    private readonly ProductService _service;
    public ProductManagementWindow(ProductService service) { _service = service; InitializeComponent(); Loaded += async (_, _) => await LoadAsync(); }
=======
    private readonly ProductService _service = new();
    public ProductManagementWindow() { InitializeComponent(); Loaded += async (_, _) => await LoadAsync(); }
>>>>>>> origin/main

    private async Task LoadAsync()
    {
        try
        {
            ProductsGrid.ItemsSource = await _service.GetAsync(SearchBox.Text, ShowUnavailableCheck.IsChecked == true);
            Grid_SelectionChanged(this, null!);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Unable to load products", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private async void Search_TextChanged(object sender, TextChangedEventArgs e) { if (IsLoaded) await LoadAsync(); }
    private async void Filter_Changed(object sender, RoutedEventArgs e) { if (IsLoaded) await LoadAsync(); }
    private async void Refresh_Click(object sender, RoutedEventArgs e) => await LoadAsync();
    private async void New_Click(object sender, RoutedEventArgs e) { if (EditProductWindow.Show(this, null) is { } product) { await SaveAndRefresh(product); } }
    private async void Edit_Click(object sender, RoutedEventArgs e) { if (ProductsGrid.SelectedItem is Product current && EditProductWindow.Show(this, current) is { } product) await SaveAndRefresh(product); }

    private async Task SaveAndRefresh(Product product)
    {
        try { await _service.SaveAsync(product); await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not save product", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private async void Deactivate_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not Product product) return;
        if (MessageBox.Show(this, $"Deactivate '{product.Name}'? Historical sales will be retained.", "Confirm deactivation", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { await _service.DeactivateAsync(product.Id); await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not deactivate product", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var product = ProductsGrid.SelectedItem as Product;
        SelectedName.Text = product?.Name ?? "None";
        SelectedCategory.Text = product?.Category ?? "—";
        SelectedPrice.Text = product is null ? "—" : product.Price.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"));
        EditButton.IsEnabled = product is not null;
        DeactivateButton.IsEnabled = product is { IsAvailable: true };
    }
}

internal sealed class EditProductWindow : Window
{
    private readonly TextBox _name = Field("Product name");
    private readonly TextBox _category = Field("Category");
    private readonly TextBox _description = Field("Description");
    private readonly TextBox _price = Field("0.00");
    private readonly TextBox _emoji = Field("🍽️");
    private readonly CheckBox _available = new() { Content = "Available for sale", IsChecked = true, Foreground = System.Windows.Media.Brushes.White, Margin = new Thickness(0, 8, 0, 12) };
    private readonly int _id;
    private Product? _result;

    private EditProductWindow(Product? product)
    {
        _id = product?.Id ?? 0;
        Title = product is null ? "Add product" : "Edit product";
        Width = 520; Height = 570; WindowStartupLocation = WindowStartupLocation.CenterOwner; ResizeMode = ResizeMode.NoResize;
        Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 30, 28));
        var panel = new StackPanel { Margin = new Thickness(24) };
        panel.Children.Add(new TextBlock { Text = Title, FontSize = 24, FontWeight = FontWeights.Bold, Foreground = System.Windows.Media.Brushes.White, Margin = new Thickness(0, 0, 0, 18) });
        AddField(panel, "Product name", _name); AddField(panel, "Category", _category); AddField(panel, "Description", _description); AddField(panel, "Price (INR)", _price); AddField(panel, "Emoji (optional)", _emoji);
        panel.Children.Add(_available);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var cancel = new Button { Content = "Cancel", Padding = new Thickness(18, 9, 18, 9), Margin = new Thickness(0, 0, 8, 0) }; cancel.Click += (_, _) => { DialogResult = false; };
        var save = new Button { Content = "Save product", Padding = new Thickness(18, 9, 18, 9), Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 106, 0)), Foreground = System.Windows.Media.Brushes.White, BorderThickness = new Thickness(0) }; save.Click += Save_Click;
        buttons.Children.Add(cancel); buttons.Children.Add(save); panel.Children.Add(buttons); Content = panel;
        if (product is not null) { _name.Text = product.Name; _category.Text = product.Category; _description.Text = product.Description; _price.Text = product.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture); _emoji.Text = product.Emoji; _available.IsChecked = product.IsAvailable; }
    }

    public static Product? Show(Window owner, Product? product) { var window = new EditProductWindow(product) { Owner = owner }; window.ShowDialog(); return window._result; }
    private static TextBox Field(string placeholder) => new() { Height = 36, Padding = new Thickness(9, 6, 9, 6), Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(55, 55, 52)), Foreground = System.Windows.Media.Brushes.White, BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(90, 90, 85)), ToolTip = placeholder };
    private static void AddField(Panel panel, string label, TextBox field) { panel.Children.Add(new TextBlock { Text = label, Foreground = System.Windows.Media.Brushes.Gainsboro, Margin = new Thickness(0, 5, 0, 4) }); panel.Children.Add(field); }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(_price.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var price)) { MessageBox.Show(this, "Enter a valid price, for example 125.50.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        _result = new Product { Id = _id, Name = _name.Text, Category = _category.Text, Description = _description.Text, Price = price, Emoji = _emoji.Text, IsAvailable = _available.IsChecked == true };
        DialogResult = true;
    }
}
