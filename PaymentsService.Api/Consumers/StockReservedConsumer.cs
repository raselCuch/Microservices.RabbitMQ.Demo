using MassTransit;
using Contracts.Events;

using PaymentsService.Api.Services;

namespace PaymentsService.Api.Consumers;

public class StockReservedConsumer : IConsumer<StockReservedEvent>
{
    private readonly PaymentService _paymentService;
    private readonly PaymentProcessor _processor;
    private readonly IPublishEndpoint _publishEndpoint;

    public StockReservedConsumer(
        PaymentService paymentService,
        PaymentProcessor processor,
        IPublishEndpoint publishEndpoint)
    {
        _paymentService = paymentService;
        _processor = processor;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<StockReservedEvent> context)
    {
        var message = context.Message;

        // 1️⃣ Crear pago pendiente
        var payment = await _paymentService.CreatePendingAsync(
            message.OrderId,
            amount: 100 // valor fijo didáctico
        );

        // 2️⃣ Simular pago
        var (approved, reason) = _processor.Process();

        if (approved)
        {
            await _paymentService.UpdateStatusAsync(payment, "Approved");

            await _publishEndpoint.Publish(new PaymentCompletedEvent(
                payment.OrderId,
                payment.Amount,
                DateTime.UtcNow
            ));
        }
        else
        {
            await _paymentService.UpdateStatusAsync(payment, "Failed");

            await _publishEndpoint.Publish(new PaymentFailedEvent(
                payment.OrderId,
                reason!
            ));
        }
    }
}
