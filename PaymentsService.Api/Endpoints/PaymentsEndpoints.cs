using PaymentsService.Api.Services;

namespace PaymentsService.Api.Endpoints;

public static class PaymentsEndpoints
{
    private const string ApiVersion = "/api/v1";

    public static void MapPaymentsEndpoints(this WebApplication app)
    {
        app.MapGet($"{ApiVersion}/payments", async (PaymentService service) =>
        {
            var payments = await service.GetAllAsync();
            return Results.Ok(payments);
        });

        app.MapGet($"{ApiVersion}/payments/by-order/{{orderId:guid}}",
            async (Guid orderId, PaymentService service) =>
        {
            var payment = await service.GetByOrderIdAsync(orderId);

            return payment is null
                ? Results.NotFound()
                : Results.Ok(payment);
        });
    }
}
