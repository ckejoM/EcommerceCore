using EcommerceCore.Shared.Domain;

namespace EcommerceCore.Catalog.Domain;
public sealed class Product : Entity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public string Sku { get; private set; }
    public int StockQuantity { get; private set; }

    // EF Core constructor
    private Product() { }

    public Product(string name, string description, decimal price, string sku, int initialStock)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price;
        Sku = sku;
        StockQuantity = initialStock;

        // Here we could add a Domain Event like:
        // AddDomainEvent(new ProductCreatedEvent(Id, Name));
    }

    public void DecreaseStock(int quantity)
    {
        if (StockQuantity - quantity < 0)
            throw new InvalidOperationException("Insufficient stock.");

        StockQuantity -= quantity;
    }
}
