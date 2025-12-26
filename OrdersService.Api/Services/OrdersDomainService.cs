using Microsoft.EntityFrameworkCore;
using OrdersService.Api.Data;
using OrdersService.Api.Entities;

namespace OrdersService.Api.Services;

public class OrdersDomainService
{
    private readonly OrdersDbContext _db;

    public OrdersDomainService(OrdersDbContext db)
    {
        _db = db;
    }

    public async Task<Order> CreateAsync(Order order)
    {
        order.Id = Guid.NewGuid();
        order.Status = "Created";
        order.CreatedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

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
}
