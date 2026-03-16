using EcommerceCore.Order.Data;
using EcommerceCore.Shared.Events;
using MediatR;

namespace EcommerceCore.Order.Features;
public sealed record CheckoutItem(Guid ProductId, decimal UnitPrice, int Quantity);
public sealed record CheckoutCommand(string BuyerId, List<CheckoutItem> Items) : IRequest<Guid>;
internal sealed class CheckoutCommandHandler(
    OrderDbContext dbContext,
    IMediator mediator) : IRequestHandler<CheckoutCommand, Guid>
{
    public async Task<Guid> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        var order = new Domain.Order(request.BuyerId);

        foreach(var item in request.Items)
        {
            order.AddLineItem(item.ProductId, item.UnitPrice, item.Quantity);
        }

        dbContext.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        await mediator.Publish(new OrderCreatedIntegrationEvent(order.Id, request.BuyerId), cancellationToken);

        return order.Id;
    }
}
