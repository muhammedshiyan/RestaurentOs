using Microsoft.EntityFrameworkCore;
using RestaurantOS.Data;
using RestaurantOS.Models;

namespace RestaurantOS.Application.Settings;

public sealed class RestaurantSettingsService(IDbContextFactory<RestaurantDbContext> contextFactory)
{
    public async Task<RestaurantSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var settings = await db.RestaurantSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return settings ?? new RestaurantSettings();
    }

    public async Task SaveAsync(RestaurantSettings input, CancellationToken cancellationToken = default)
    {
        Validate(input);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entity = await db.RestaurantSettings.FirstOrDefaultAsync(cancellationToken);
        if (entity is null) { entity = new RestaurantSettings(); db.RestaurantSettings.Add(entity); }
        entity.RestaurantName = input.RestaurantName.Trim();
        entity.Address = input.Address.Trim(); entity.Phone = input.Phone.Trim();
        entity.Email = input.Email.Trim(); entity.Gstin = input.Gstin.Trim().ToUpperInvariant();
        entity.CurrencyCode = "INR"; entity.CurrencySymbol = "₹"; entity.TimeZoneId = "Asia/Kolkata";
        entity.DefaultTaxRate = input.DefaultTaxRate; entity.ReceiptFooter = input.ReceiptFooter.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void Validate(RestaurantSettings s)
    {
        if (string.IsNullOrWhiteSpace(s.RestaurantName) || s.RestaurantName.Trim().Length > 160) throw new ArgumentException("Restaurant name is required (maximum 160 characters).");
        if (s.Address.Length > 500 || s.Phone.Length > 30 || s.Email.Length > 254 || s.Gstin.Length > 15 || s.ReceiptFooter.Length > 300) throw new ArgumentException("One or more settings fields exceed their allowed length.");
        if (s.DefaultTaxRate < 0 || s.DefaultTaxRate > 100) throw new ArgumentException("Tax rate must be between 0 and 100 percent.");
        if (!string.IsNullOrWhiteSpace(s.Email) && !System.Net.Mail.MailAddress.TryCreate(s.Email, out _)) throw new ArgumentException("Enter a valid email address.");
        if (!string.IsNullOrWhiteSpace(s.Gstin) && !System.Text.RegularExpressions.Regex.IsMatch(s.Gstin, "^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$")) throw new ArgumentException("GSTIN format is invalid.");
    }
}
