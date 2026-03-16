using EcommerceCore.Shared.Domain;

namespace EcommerceCore.Order.Domain;
public sealed class Order : Entity
{
    public string BuyerId { get; private set; } = string.Empty;
    public DateTime OrderDate { get; private set; }

    private readonly List<OrderLine> _orderLines = new();
    public IReadOnlyCollection<OrderLine> OrderLines => _orderLines.AsReadOnly();

    public decimal TotalAmount => _orderLines.Sum(x => x.UnitPrice * x.Quantity);

    private Order() { } // EF Core

    public Order(string buyerId)
    {
        Id = Guid.NewGuid();
        BuyerId = buyerId;
        OrderDate = DateTime.UtcNow;
    }

    public void AddLineItem(Guid productId, decimal unitPrice, int quantity)
    {
        _orderLines.Add(new OrderLine(productId, unitPrice, quantity));
    }
}