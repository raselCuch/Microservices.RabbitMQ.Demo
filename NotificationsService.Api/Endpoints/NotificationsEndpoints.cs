using NotificationsService.Api.Services;

namespace NotificationsService.Api.Endpoints;

public static class NotificationsEndpoints
{
    private const string ApiVersion = "/api/v1";

    public static void MapNotificationsEndpoints(this WebApplication app)
    {
        app.MapGet($"{ApiVersion}/notifications",
            async (NotificationLogService service) =>
                Results.Ok(await service.GetAllAsync()));
    }
}
