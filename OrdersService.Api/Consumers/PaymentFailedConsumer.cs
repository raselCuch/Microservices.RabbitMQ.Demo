using Contracts.Events;
using MassTransit;

using OrdersService.Api.Services;

namespace OrdersService.Api.Consumers;

public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
{
    private readonly OrdersDomainService _orderService;
    private readonly IPublishEndpoint _publishEndpoint;

    public PaymentFailedConsumer(
        OrdersDomainService orderService,
        IPublishEndpoint publishEndpoint)
    {
        _orderService = orderService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
    {
        var message = context.Message;

        var order = await _orderService.GetByIdAsync(message.OrderId);
        if (order is null) return;

        await _orderService.CancelAsync(order, message.Reason);

        await _publishEndpoint.Publish(new OrderCancelledEvent(
            order.Id,
            message.Reason,
            DateTime.UtcNow
        ));
    }
}
