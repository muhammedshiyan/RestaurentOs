using System.Windows;
using RestaurantOS.Application.Settings;
using RestaurantOS.Models;

namespace RestaurantOS.Views;

public partial class RestaurantSettingsWindow : Window
{
    private readonly RestaurantSettingsService _service;
    public RestaurantSettingsWindow(RestaurantSettingsService service)
    {
        _service = service; InitializeComponent(); Loaded += async (_, _) => await LoadAsync();
    }
    private async Task LoadAsync()
    {
        try { var s = await _service.GetAsync(); NameBox.Text=s.RestaurantName; AddressBox.Text=s.Address; PhoneBox.Text=s.Phone; EmailBox.Text=s.Email; GstinBox.Text=s.Gstin; TaxBox.Text=s.DefaultTaxRate.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture); FooterBox.Text=s.ReceiptFooter; }
        catch(Exception ex) { StatusText.Text="Could not load settings: "+ex.Message; }
    }
    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if(!decimal.TryParse(TaxBox.Text,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out var tax)) { StatusText.Text="Enter a valid tax rate, e.g. 5 or 18."; return; }
        try { await _service.SaveAsync(new RestaurantSettings { RestaurantName=NameBox.Text, Address=AddressBox.Text, Phone=PhoneBox.Text, Email=EmailBox.Text, Gstin=GstinBox.Text, DefaultTaxRate=tax, ReceiptFooter=FooterBox.Text }); StatusText.Text="Settings saved successfully."; }
        catch(Exception ex) { StatusText.Text=ex.Message; }
    }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
