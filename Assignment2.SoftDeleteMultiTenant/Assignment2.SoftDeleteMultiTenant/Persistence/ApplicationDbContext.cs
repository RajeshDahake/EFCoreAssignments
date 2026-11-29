using Assignment2.SoftDeleteMultiTenant.Entities;
using Assignment2.SoftDeleteMultiTenant.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.SoftDeleteMultiTenant.Persistence;

public class ApplicationDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantProvider tenantProvider)
        : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    // Current tenant used in global query filters.
    // EF Core evaluates this value at query execution time.
    public int CurrentTenantId => _tenantProvider.GetTenantId();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasQueryFilter(
                product =>
                    !product.IsDeleted &&
                    product.TenantId == CurrentTenantId);

        // Explicitly configure decimal precision for Price.
        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);
    }
}