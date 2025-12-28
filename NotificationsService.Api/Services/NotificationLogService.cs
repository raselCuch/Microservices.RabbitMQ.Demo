using Microsoft.EntityFrameworkCore;

using NotificationsService.Api.Data;
using NotificationsService.Api.DTOs;
using NotificationsService.Api.Entities;

namespace NotificationsService.Api.Services;

public class NotificationLogService
{
    private readonly NotificationsDbContext _db;

    public NotificationLogService(NotificationsDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Guid orderId, string type, string message)
    {
        var log = new NotificationLog
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Type = type,
            Message = message,
            SentAt = DateTime.UtcNow
        };

        _db.NotificationLogs.Add(log);
        await _db.SaveChangesAsync();
    }

    public async Task<List<NotificationLogResponse>> GetAllAsync()
    {
        return await _db.NotificationLogs
            .OrderByDescending(x => x.SentAt)
            .Select(x => new NotificationLogResponse(
                x.Id,
                x.OrderId,
                x.Type,
                x.Message,
                x.SentAt
            ))
            .ToListAsync();
    }
}
