using Microsoft.EntityFrameworkCore;
using MassTransit;

using Contracts.Events;

using OrdersService.Api.Data;
using OrdersService.Api.Entities;

namespace OrdersService.Api.Services;

public class OrdersDomainService
{
    private readonly OrdersDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;


    public OrdersDomainService(
        OrdersDbContext db,
        IPublishEndpoint publishEndpoint)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Order> CreateAsync(Order order)
    {
        order.Id = Guid.NewGuid();
        order.Status = "Created";
        order.CreatedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        await _publishEndpoint.Publish(new OrderCreatedEvent(
            order.Id,
            order.CustomerName,
            order.TotalAmount,
            order.CreatedAt
        ));

        return order;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await _db.Orders.ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _db.Orders.FindAsync(id);
    }

    // public async Task<Order?> GetByIdAsync(Guid orderId)
    // {
    //     return await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
    // }

    public async Task CompleteAsync(Order order)
    {
        order.Status = "Completed";
        order.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task CancelAsync(Order order, string reason)
    {
        order.Status = "Cancelled";
        order.UpdatedAt = DateTime.UtcNow;

        // (opcional) aquí podrías guardar el reason en el futuro
        await _db.SaveChangesAsync();
    }
}
