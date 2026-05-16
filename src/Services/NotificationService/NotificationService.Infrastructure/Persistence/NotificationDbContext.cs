using Microsoft.EntityFrameworkCore;
using NotificationService.Domain;

namespace NotificationService.Infrastructure.Persistence;

public sealed class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
    public DbSet<InAppNotification> InAppNotifications => Set<InAppNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationLog>(b =>
        {
            b.ToTable("NotificationLogs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).HasMaxLength(100).IsRequired();
            b.Property(x => x.Recipient).HasMaxLength(320).IsRequired();
            b.Property(x => x.Subject).HasMaxLength(500).IsRequired();
            b.Property(x => x.Status).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<InAppNotification>(b =>
        {
            b.ToTable("InAppNotifications");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Body).HasMaxLength(2000).IsRequired();
            b.Property(x => x.Category).HasMaxLength(50).IsRequired();
            b.Property(x => x.ReferenceKey).HasMaxLength(200).IsRequired();
            b.HasIndex(x => new { x.UserId, x.ReferenceKey }).IsUnique();
            b.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt });
        });
    }
}
