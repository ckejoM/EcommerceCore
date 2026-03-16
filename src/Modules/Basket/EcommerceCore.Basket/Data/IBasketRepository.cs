using EcommerceCore.Basket.Domain;
using StackExchange.Redis;
using System.Text.Json;

namespace EcommerceCore.Basket.Data;
public interface IBasketRepository
{
    Task<ShoppingCart?> GetBasketAsync(string buyerId);
    Task<ShoppingCart> UpdateBasketAsync(ShoppingCart basket);
    Task DeleteBasketAsync(string buyerId);
}

public sealed class RedisBasketRepository : IBasketRepository
{
    private readonly IDatabase _database;
    public RedisBasketRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }
    public async Task<ShoppingCart?> GetBasketAsync(string buyerId)
    {
        var data = await _database.StringGetAsync(buyerId);
        if (data.IsNullOrEmpty) return null;

        return JsonSerializer.Deserialize<ShoppingCart>(data!);
    }

    public async Task<ShoppingCart> UpdateBasketAsync(ShoppingCart basket)
    {
        // Store the basket with a 30-day expiration
        var created = await _database.StringSetAsync(
            basket.BuyerId,
            JsonSerializer.Serialize(basket),
            TimeSpan.FromDays(30));

        if (!created) throw new Exception("Problem persisting the basket to Redis.");

        return await GetBasketAsync(basket.BuyerId) ?? basket;
    }

    public async Task DeleteBasketAsync(string buyerId)
    {
        await _database.KeyDeleteAsync(buyerId);
    }
}