using MediatR;

namespace EcommerceCore.Shared.Events;
public record OrderCreatedIntegrationEvent(Guid OrderId, string BuyerId) : INotification;