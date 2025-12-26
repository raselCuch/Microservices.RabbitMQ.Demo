namespace Contracts.Events;

public record PaymentCompletedEvent(
    Guid OrderId,
    decimal Amount,
    DateTime PaidAt
);
