using EcommerceCore.Basket.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace EcommerceCore.Basket;
public static class BasketModule
{
    public static IServiceCollection AddBasketModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var config = ConfigurationOptions.Parse(configuration.GetConnectionString("Redis")!, true);
            return ConnectionMultiplexer.Connect(config);
        });

        services.AddScoped<IBasketRepository, RedisBasketRepository>();

        return services;
    }
}
