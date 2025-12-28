namespace NotificationsService.Api.DTOs;

public record NotificationLogResponse(
    Guid Id,
    Guid OrderId,
    string Type,
    string Message,
    DateTime SentAt
);
