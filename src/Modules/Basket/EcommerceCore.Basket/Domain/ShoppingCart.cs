using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCore.Basket.Domain;
public sealed class ShoppingCart
{
    public string BuyerId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
    public ShoppingCart() { }
    public ShoppingCart(string buyerId)
    {
        BuyerId = buyerId;
    }
    public decimal TotalPrice => Items.Sum(x => x.UnitPrice * x.Quantity);
}

public class CartItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}