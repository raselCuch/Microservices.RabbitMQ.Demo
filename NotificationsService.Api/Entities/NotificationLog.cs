namespace NotificationsService.Api.Entities;

public class NotificationLog
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }

    public string Type { get; set; } = default!;
    public string Message { get; set; } = default!;

    public DateTime SentAt { get; set; }
}
