using Assignment5.HighConcurrencyOrderReservation.Entities;
using Microsoft.EntityFrameworkCore;

namespace Assignment5.HighConcurrencyOrderReservation.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<InventoryReservation> InventoryReservations
        => Set<InventoryReservation>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(x => x.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<Order>()
            .HasIndex(x => x.IdempotencyKey)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}