using FluentValidation;

using OrdersService.Api.DTOs;
using OrdersService.Api.Entities;
using OrdersService.Api.Services;

namespace OrdersService.Api.Orders.Endpoints;

public static class OrdersEndpoints
{
    public static void MapOrdersEndpoints(this WebApplication app)
    {
        const string apiVersion = "/api/v1";

        app.MapPost($"{apiVersion}/orders", async (
            CreateOrderRequest request,
            IValidator<CreateOrderRequest> validator,
            OrdersDomainService ordersService) =>
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    error = e.ErrorMessage
                });

                return Results.BadRequest(new
                {
                    message = "Validation failed",
                    errors
                });
            }

            var order = new Order
            {
                CustomerName = request.CustomerName,
                TotalAmount = request.TotalAmount
            };

            var createdOrder = await ordersService.CreateAsync(order);

            var response = new OrderResponse(
                createdOrder.Id,
                createdOrder.CustomerName,
                createdOrder.TotalAmount,
                createdOrder.Status,
                createdOrder.CreatedAt
            );

            return Results.Created(
                $"{apiVersion}/orders/{response.Id}",
                response
            );
        });

        app.MapGet($"{apiVersion}/orders", async (
            OrdersDomainService ordersService) =>
        {
            var orders = await ordersService.GetAllAsync();

            var response = orders.Select(o => new OrderResponse(
                o.Id,
                o.CustomerName,
                o.TotalAmount,
                o.Status,
                o.CreatedAt
            ));

            return Results.Ok(response);
        });

        app.MapGet($"{apiVersion}/orders/{{id:guid}}", async (
            Guid id,
            OrdersDomainService ordersService) =>
        {
            var order = await ordersService.GetByIdAsync(id);
            if (order is null) return Results.NotFound();

            var response = new OrderResponse(
                order.Id,
                order.CustomerName,
                order.TotalAmount,
                order.Status,
                order.CreatedAt
            );

            return Results.Ok(response);
        });
    }
}
