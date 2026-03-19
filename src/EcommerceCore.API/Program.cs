using EcommerceCore.Basket;
using EcommerceCore.Catalog;
using EcommerceCore.Order;
using EcommerceCore.Shared.Behaviors;
using FluentValidation;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddBasketModule(configuration)
    .AddCatalogModule(configuration)
    .AddOrderModule(configuration);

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

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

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
app.UseCors("AllowAngularClient");
app.UseAuthorization();
app.MapControllers();

app.Run();