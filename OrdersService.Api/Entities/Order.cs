namespace OrdersService.Api.Entities;

public class Order
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = default!;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Created";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
