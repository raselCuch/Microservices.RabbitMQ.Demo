namespace InventoryService.Api.DTOs;

public record ProductResponse(
    Guid Id,
    string Name,
    int AvailableStock
);
