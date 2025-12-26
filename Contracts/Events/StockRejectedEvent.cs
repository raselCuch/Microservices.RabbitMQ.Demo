namespace Contracts.Events;

public record StockRejectedEvent(
    Guid OrderId,
    string Reason
);
