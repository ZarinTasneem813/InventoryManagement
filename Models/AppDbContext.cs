using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

        public DbSet<SalesOrder> SalesOrders { get; set; }

        public DbSet<StockTransaction> StockTransactions { get; set; }
    }
}