using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace RestaurantOS.Data;

public sealed class DatabaseInitializer(IDbContextFactory<RestaurantDbContext> contextFactory, ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (await db.Database.CanConnectAsync(cancellationToken))
            await AdoptLegacyEnsureCreatedDatabaseAsync(db, cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);
        await EnsureDefaultSettingsAsync(db, cancellationToken);
        await SeedData.EnsureSeededAsync(db);
        logger.LogInformation("RestaurantOS database initialization completed.");
    }

    private static async Task AdoptLegacyEnsureCreatedDatabaseAsync(RestaurantDbContext db, CancellationToken ct)
    {
        // Existing versions used EnsureCreatedAsync and therefore have tables but no migration history.
        // Adopt only when all three known legacy tables exist; never drop or recreate user data.
        var sql = """
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Sales', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.SaleItems', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Products', N'Name') IS NOT NULL
   AND COL_LENGTH(N'dbo.Sales', N'Total') IS NOT NULL
   AND COL_LENGTH(N'dbo.SaleItems', N'SaleId') IS NOT NULL
   AND OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.__EFMigrationsHistory (
        MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY,
        ProductVersion nvarchar(32) NOT NULL
    );
    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'202611290001_InitialSchema', N'10.0.0');
END
""";
        await db.Database.ExecuteSqlRawAsync(sql, ct);
    }

    private static async Task EnsureDefaultSettingsAsync(RestaurantDbContext db, CancellationToken ct)
    {
        if (!await db.RestaurantSettings.AnyAsync(ct))
        {
            db.RestaurantSettings.Add(new Models.RestaurantSettings());
            await db.SaveChangesAsync(ct);
        }
    }
}
