using EcommerceCore.Basket.Data;
using EcommerceCore.Basket.Domain;
using MediatR;

namespace EcommerceCore.Basket.Features;
public sealed record UpdateBasketCommand(ShoppingCart Cart) : IRequest<ShoppingCart>;

internal sealed class UpdateBasketCommandHandler(IBasketRepository basketRepository) : IRequestHandler<UpdateBasketCommand, ShoppingCart>
{
    public async Task<ShoppingCart> Handle(UpdateBasketCommand request, CancellationToken cancellationToken)
    {
        // In a real scenario, we might want to verify product prices from the Catalog module here.
        // For now, we trust the incoming state and persist it.
        return await basketRepository.UpdateBasketAsync(request.Cart);
    }
}
