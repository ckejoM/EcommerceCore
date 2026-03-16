using EcommerceCore.Order.Domain;
using Microsoft.EntityFrameworkCore;

namespace EcommerceCore.Order.Data;
public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<Domain.Order> Orders => Set<Domain.Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("orders");

        modelBuilder.Entity<Domain.Order>(mb =>
        {
            mb.HasKey(o => o.Id);
            mb.Property(o => o.BuyerId).IsRequired().HasMaxLength(100);

            // Configure the 1-to-many relationship
            mb.HasMany(o => o.OrderLines)
             .WithOne()
             .HasForeignKey("OrderId")
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderLine>(mb =>
        {
            mb.HasKey(ol => ol.Id);
            mb.Property(ol => ol.UnitPrice).HasPrecision(18, 2);
        });
    }
}
