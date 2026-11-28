using ECommerceOrderInventory.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderInventory.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(x => x.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<Product>()
            .HasQueryFilter(x => !x.IsDeleted);

        modelBuilder.Entity<Product>()
            .HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 60000,
                    StockQuantity = 1,
                    IsDeleted = false
                });

        base.OnModelCreating(modelBuilder);
    }
}