using Microsoft.EntityFrameworkCore;
using PaymentsService.Api.Entities;

namespace PaymentsService.Api.Data;

public class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.OrderId)
                  .IsRequired();

            entity.Property(p => p.Amount)
                  .HasPrecision(18, 2)
                  .IsRequired();

            entity.Property(p => p.Status)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(p => p.CreatedAt)
                  .IsRequired();
        });
    }
}
