-- Optional manual equivalent of migration 202611290002_AddRestaurantSettings.
-- Prefer application startup / dotnet ef database update. Do not run if migration is already applied.
IF OBJECT_ID(N'dbo.RestaurantSettings', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.RestaurantSettings (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RestaurantSettings PRIMARY KEY,
  RestaurantName nvarchar(160) NOT NULL, Address nvarchar(500) NOT NULL, Phone nvarchar(30) NOT NULL,
  Email nvarchar(254) NOT NULL, Gstin nvarchar(15) NOT NULL, CurrencyCode nvarchar(3) NOT NULL,
  CurrencySymbol nvarchar(5) NOT NULL, TimeZoneId nvarchar(80) NOT NULL, DefaultTaxRate decimal(5,2) NOT NULL,
  ReceiptFooter nvarchar(300) NOT NULL, CreatedAtUtc datetime2 NOT NULL, UpdatedAtUtc datetime2 NOT NULL
 );
END;
IF OBJECT_ID(N'dbo.AppSettings', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.AppSettings (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppSettings PRIMARY KEY,
  [Key] nvarchar(100) NOT NULL, [Value] nvarchar(2000) NOT NULL, UpdatedAtUtc datetime2 NOT NULL
 );
 CREATE UNIQUE INDEX IX_AppSettings_Key ON dbo.AppSettings([Key]);
END;
