namespace OrdersService.Api.DTOs;

public record CreateOrderRequest(
    string CustomerName,
    decimal TotalAmount
);
