namespace InventoryService.Api.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AvailableStock { get; set; }

    public List<StockReservation> StockReservations { get; set; } = new();
}
