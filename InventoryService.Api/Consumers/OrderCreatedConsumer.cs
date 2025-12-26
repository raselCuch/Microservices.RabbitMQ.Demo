using Contracts.Events;
using InventoryService.Api.Data;
using InventoryService.Api.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Api.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly InventoryDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderCreatedConsumer(
        InventoryDbContext db,
        IPublishEndpoint publishEndpoint)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;

        // 📌 Regla del ejercicio: siempre el mismo producto
        var product = await _db.Products.FirstAsync();

        var reservation = new StockReservation
        {
            Id = Guid.NewGuid(),
            OrderId = message.OrderId,
            ProductId = product.Id,
            Quantity = 1,
            CreatedAt = DateTime.UtcNow
        };

        if (product.AvailableStock > 0) // hay stock -> StockReservedEvent
        {
            product.AvailableStock -= 1;
            reservation.Status = "Reserved";

            _db.StockReservations.Add(reservation);
            await _db.SaveChangesAsync();

            await _publishEndpoint.Publish(new StockReservedEvent(
                message.OrderId,
                product.Id
            ));
        }
        else // no hay stock -> StockRejectedEvent
        {
            reservation.Status = "Rejected";

            _db.StockReservations.Add(reservation);
            await _db.SaveChangesAsync();

            await _publishEndpoint.Publish(new StockRejectedEvent(
                message.OrderId,
                "No stock available"
            ));
        }
    }
}
