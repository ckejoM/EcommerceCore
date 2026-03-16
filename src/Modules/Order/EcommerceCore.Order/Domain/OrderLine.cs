using EcommerceCore.Shared.Domain;

namespace EcommerceCore.Order.Domain;

public sealed class OrderLine : Entity
{
    public Guid ProductId { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    private OrderLine() { } // EF Core

    internal OrderLine(Guid productId, decimal unitPrice, int quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}