using EcommerceCore.Basket.Data;
using EcommerceCore.Shared.Events;
using MediatR;

namespace EcommerceCore.Basket.Features;
internal sealed class ClearBasketOnOrderCreatedEvent(IBasketRepository basketRepository)
    : INotificationHandler<OrderCreatedIntegrationEvent>
{
    public async Task Handle(OrderCreatedIntegrationEvent notification, CancellationToken cancellationToken)
    {
        await basketRepository.DeleteBasketAsync(notification.BuyerId);
    }
}