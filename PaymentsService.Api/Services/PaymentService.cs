using Microsoft.EntityFrameworkCore;
using PaymentsService.Api.Data;
using PaymentsService.Api.DTOs;

namespace PaymentsService.Api.Services;

public class PaymentService
{
    private readonly PaymentsDbContext _db;

    public PaymentService(PaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<List<PaymentResponse>> GetAllAsync()
    {
        return await _db.Payments
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PaymentResponse(
                p.Id,
                p.OrderId,
                p.Amount,
                p.Status,
                p.CreatedAt
            ))
            .ToListAsync();
    }

    public async Task<PaymentResponse?> GetByOrderIdAsync(Guid orderId)
    {
        return await _db.Payments
            .Where(p => p.OrderId == orderId)
            .Select(p => new PaymentResponse(
                p.Id,
                p.OrderId,
                p.Amount,
                p.Status,
                p.CreatedAt
            ))
            .FirstOrDefaultAsync();
    }
}
