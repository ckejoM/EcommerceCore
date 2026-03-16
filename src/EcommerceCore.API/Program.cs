using EcommerceCore.Basket;
using EcommerceCore.Basket.Data;
using EcommerceCore.Catalog;
using EcommerceCore.Catalog.Data;
using EcommerceCore.Order;
using EcommerceCore.Order.Data;
using EcommerceCore.Shared.Behaviors;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var configuration = ConfigurationOptions.Parse(builder.Configuration.GetConnectionString("Redis")!, true);
    return ConnectionMultiplexer.Connect(configuration);
});

// Register Basket Repository
builder.Services.AddScoped<IBasketRepository, RedisBasketRepository>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);

    // Register assemblies for modules here as we add them
    cfg.RegisterServicesFromAssembly(typeof(ICatalogModule).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(IBasketModule).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(IOrderModule).Assembly);

    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(typeof(ICatalogModule).Assembly);

// Register Catalog Database Context
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EcommerceCoreDb")));

// Register Order Database Context
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EcommerceCoreDb")));

// Add basic controller support and native .NET 9 OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Map the OpenAPI document endpoint
    app.MapOpenApi();

    // Map the Scalar UI endpoint (accessible at /scalar/v1 by default)
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();