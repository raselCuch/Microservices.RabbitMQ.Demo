namespace InventoryService.Api.DTOs;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public int AvailableStock { get; set; }
}
