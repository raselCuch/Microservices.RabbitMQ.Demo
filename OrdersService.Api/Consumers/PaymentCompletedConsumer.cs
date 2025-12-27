using Contracts.Events;
using MassTransit;

using OrdersService.Api.Services;

namespace OrdersService.Api.Consumers;

public class PaymentCompletedConsumer : IConsumer<PaymentCompletedEvent>
{
    private readonly OrdersDomainService _orderService;
    private readonly IPublishEndpoint _publishEndpoint;

    public PaymentCompletedConsumer(
        OrdersDomainService orderService,
        IPublishEndpoint publishEndpoint)
    {
        _orderService = orderService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var message = context.Message;

        var order = await _orderService.GetByIdAsync(message.OrderId);
        if (order is null) return;

        await _orderService.CompleteAsync(order);

        await _publishEndpoint.Publish(new OrderCompletedEvent(
            order.Id,
            DateTime.UtcNow
        ));
    }
}
