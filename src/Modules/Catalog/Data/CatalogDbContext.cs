using EcommerceCore.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace EcommerceCore.Catalog.Data;
public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // STRICT ISOLATION: All catalog tables go into the "catalog" schema
        modelBuilder.HasDefaultSchema("catalog");

        modelBuilder.Entity<Product>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Name).IsRequired().HasMaxLength(200);
            b.Property(p => p.Sku).IsRequired().HasMaxLength(50);
            b.HasIndex(p => p.Sku).IsUnique(); // Enforce unique SKUs
            b.Property(p => p.Price).HasPrecision(18, 2);
        });
    }
}
