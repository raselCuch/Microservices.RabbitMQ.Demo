using Contracts.Events;
using MassTransit;

using NotificationsService.Api.Services;

namespace NotificationsService.Api.Consumers;

public class OrderCompletedConsumer : IConsumer<OrderCompletedEvent>
{
    private readonly NotificationLogService _service;

    public OrderCompletedConsumer(NotificationLogService service)
    {
        _service = service;
    }

    public async Task Consume(ConsumeContext<OrderCompletedEvent> context)
    {
        var e = context.Message;
        await _service.AddAsync(
            e.OrderId,
            "OrderCompleted",
            "Orden completada correctamente"
        );
    }
}
