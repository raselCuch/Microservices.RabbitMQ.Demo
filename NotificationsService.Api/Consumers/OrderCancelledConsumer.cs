using Contracts.Events;
using MassTransit;

using NotificationsService.Api.Services;

namespace NotificationsService.Api.Consumers;

public class OrderCancelledConsumer : IConsumer<OrderCancelledEvent>
{
    private readonly NotificationLogService _service;

    public OrderCancelledConsumer(NotificationLogService service)
    {
        _service = service;
    }

    public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
    {
        var e = context.Message;
        await _service.AddAsync(
            e.OrderId,
            "OrderCancelled",
            $"Orden cancelada: {e.Reason}"
        );
    }
}
