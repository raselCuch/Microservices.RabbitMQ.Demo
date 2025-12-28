using Microsoft.EntityFrameworkCore;

using NotificationsService.Api.Entities;

namespace NotificationsService.Api.Data;

public class NotificationsDbContext : DbContext
{
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options)
        : base(options) { }

    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationLog>(e =>
        {
            e.ToTable("NotificationLogs");
            e.HasKey(x => x.Id);

            e.Property(x => x.Type).HasMaxLength(50).IsRequired();
            e.Property(x => x.Message).HasMaxLength(500).IsRequired();
            e.Property(x => x.SentAt).IsRequired();
        });
    }
}
