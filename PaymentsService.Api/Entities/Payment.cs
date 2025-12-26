namespace PaymentsService.Api.Entities;

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = default!; 
    // Pending | Approved | Failed

    public DateTime CreatedAt { get; set; }
}
