namespace Contracts.Events;

public record StockReservedEvent(
    Guid OrderId,
    Guid ProductId
);
