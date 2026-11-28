using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RestaurantOS.Data;

#nullable disable
namespace RestaurantOS.Data.Migrations;

[DbContext(typeof(RestaurantDbContext))]
[Migration("202611290001_InitialSchema")]
public partial class InitialSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Products", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
            Category = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
            Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
            IsAvailable = table.Column<bool>(type: "bit", nullable: false),
            Emoji = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Products", x => x.Id));

        migrationBuilder.CreateTable(name: "Sales", columns: table => new
        {
            Id = table.Column<long>(type: "bigint", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            OrderType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            Subtotal = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
            Tax = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
            Discount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
            Total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
            PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Sales", x => x.Id));

        migrationBuilder.CreateTable(name: "SaleItems", columns: table => new
        {
            Id = table.Column<long>(type: "bigint", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            SaleId = table.Column<long>(type: "bigint", nullable: false),
            ProductId = table.Column<int>(type: "int", nullable: false),
            ProductName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
            UnitPrice = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
            Quantity = table.Column<int>(type: "int", nullable: false),
            LineTotal = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_SaleItems", x => x.Id); table.ForeignKey("FK_SaleItems_Sales_SaleId", x => x.SaleId, "Sales", "Id", onDelete: ReferentialAction.Cascade); });

        migrationBuilder.CreateIndex(name: "IX_Products_Name_Category", table: "Products", columns: new[] { "Name", "Category" });
        migrationBuilder.CreateIndex(name: "IX_SaleItems_SaleId", table: "SaleItems", column: "SaleId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("SaleItems"); migrationBuilder.DropTable("Products"); migrationBuilder.DropTable("Sales");
    }
}
