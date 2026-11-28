using Microsoft.EntityFrameworkCore;
using ProductCatalogSystem.Models;

namespace ProductCatalogSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //----------------------------------
        // Query Filter
        //----------------------------------

        modelBuilder.Entity<Product>()
            .HasQueryFilter(product =>
                !product.IsDeleted);

        //----------------------------------
        // Decimal Precision
        //----------------------------------

        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(orderItem => orderItem.UnitPrice)
            .HasPrecision(18, 2);

        //----------------------------------
        // Seed Data
        //----------------------------------

        modelBuilder.Entity<Product>()
            .HasData(
                new Product
                {
                    Id = 1,
                    Name = "Dell Laptop",
                    Category = "Electronics",
                    Price = 65000,
                    StockQuantity = 10,
                    IsDeleted = false
                },
                new Product
                {
                    Id = 2,
                    Name = "Wireless Mouse",
                    Category = "Electronics",
                    Price = 1500,
                    StockQuantity = 25,
                    IsDeleted = true
                },
                new Product
                {
                    Id = 3,
                    Name = "Mechanical Keyboard",
                    Category = "Electronics",
                    Price = 4500,
                    StockQuantity = 15,
                    IsDeleted = false
                });
    }
}