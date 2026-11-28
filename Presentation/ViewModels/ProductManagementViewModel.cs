using System.Collections.ObjectModel;
using RestaurantOS.Application.Products;
using RestaurantOS.Models;
using RestaurantOS.Presentation.Mvvm;

namespace RestaurantOS.Presentation.ViewModels;

/// <summary>MVVM-ready product catalogue state; UI windows can bind to this view model.</summary>
public sealed class ProductManagementViewModel(ProductService products) : ObservableObject
{
    private string _searchText = string.Empty;
    public ObservableCollection<Product> Products { get; } = new();
    public string SearchText { get => _searchText; set => SetProperty(ref _searchText, value); }
    public AsyncRelayCommand RefreshCommand => new(async () => await RefreshAsync());
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        var items = await products.GetAsync(SearchText, includeUnavailable: true, cancellationToken);
        Products.Clear(); foreach (var item in items) Products.Add(item);
    }
}
