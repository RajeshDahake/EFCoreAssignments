
using CommerceOrderAnalytics.Models;
using Microsoft.EntityFrameworkCore;

namespace CommerceOrderAnalytics.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.OrderNumber)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(o => o.OrderNumber)
                .IsUnique();

            entity.Property(o => o.CustomerName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            entity.HasIndex(o => o.Status);

            entity.HasIndex(o => o.OrderDate);
        });
    }
}