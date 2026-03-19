using EcommerceCore.Catalog.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EcommerceCore.Catalog.Features;
public sealed record ProductDto(Guid Id, string Name, string Description, decimal Price);
public sealed record GetProductsQuery() :IRequest<List<ProductDto>>;
internal sealed class GetProductsQueryHandler(CatalogDbContext dbContext) : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price))
            .ToListAsync(cancellationToken);
    }
}