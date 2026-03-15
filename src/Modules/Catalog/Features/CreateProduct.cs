using EcommerceCore.Catalog.Data;
using EcommerceCore.Catalog.Domain;
using MediatR;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    string Sku,
    int InitialStock) : IRequest<Guid>;
internal sealed class CreateProductCommandHandler(CatalogDbContext dbContext) 
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
            (request.Name, 
            request.Description, 
            request.Price, 
            request.Sku, 
            request.InitialStock);

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}