namespace PaymentsService.Api.Services;

public class PaymentProcessor
{
    private static readonly Random _random = new();

    private static readonly string[] FailureReasons =
    {
        "Tarjeta rechazada",
        "Fondos insuficientes",
        "Timeout con el proveedor",
        "Pago bloqueado por seguridad"
    };

    public (bool approved, string? reason) Process()
    {
        var chance = _random.Next(1, 101); // 1..100

        if (chance <= 60)
        {
            return (true, null); // Approved
        }

        var reason = FailureReasons[_random.Next(FailureReasons.Length)];
        return (false, reason);
    }
}
