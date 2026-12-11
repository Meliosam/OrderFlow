namespace OrderFlow.Contracts;

public record OrderCreatedEvent(
    Guid EventId,
    Guid OrderId,
    Guid CustomerId,
    decimal Total,
    DateTime OccurredAt);