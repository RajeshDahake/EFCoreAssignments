using Assignment1.InventoryConcurrency.Entities;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.InventoryConcurrency.Persistence;

public class CommerceDbContext : DbContext
{
    public CommerceDbContext(
        DbContextOptions<CommerceDbContext> options)
        : base(options)
    {
    }

    public DbSet<ProductInventory> ProductInventories
        => Set<ProductInventory>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductInventory>()
            .Property(x => x.RowVersion)
            .IsRowVersion();

        base.OnModelCreating(modelBuilder);
    }
}