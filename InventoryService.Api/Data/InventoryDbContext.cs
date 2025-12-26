using Microsoft.EntityFrameworkCore;

using InventoryService.Api.Entities;

namespace InventoryService.Api.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name)
                .HasMaxLength(200)
                .IsRequired();

            e.HasMany(p => p.StockReservations)
             .WithOne(sr => sr.Product)
             .HasForeignKey(sr => sr.ProductId);
        });

        modelBuilder.Entity<StockReservation>(e =>
        {
            e.Property(sr => sr.Status)
                .HasMaxLength(50)
                .IsRequired();
        });
    }
}
