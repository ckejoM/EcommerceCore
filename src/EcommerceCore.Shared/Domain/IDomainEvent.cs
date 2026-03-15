using MediatR;

namespace EcommerceCore.Shared.Domain;
public interface IDomainEvent : INotification
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
