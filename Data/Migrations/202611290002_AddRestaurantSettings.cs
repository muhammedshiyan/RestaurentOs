using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RestaurantOS.Data;

#nullable disable
namespace RestaurantOS.Data.Migrations;

[DbContext(typeof(RestaurantDbContext))]
[Migration("202611290002_AddRestaurantSettings")]
public partial class AddRestaurantSettings : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "RestaurantSettings", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            RestaurantName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
            Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
            Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
            Gstin = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
            CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
            CurrencySymbol = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
            TimeZoneId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
            DefaultTaxRate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
            ReceiptFooter = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
            CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
            UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_RestaurantSettings", x => x.Id));

        migrationBuilder.CreateTable(name: "AppSettings", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            Value = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
            UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_AppSettings", x => x.Id));
        migrationBuilder.CreateIndex(name: "IX_AppSettings_Key", table: "AppSettings", column: "Key", unique: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    { migrationBuilder.DropTable("AppSettings"); migrationBuilder.DropTable("RestaurantSettings"); }
}
