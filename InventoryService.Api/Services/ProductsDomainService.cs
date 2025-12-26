using Microsoft.EntityFrameworkCore;

using InventoryService.Api.Data;
using InventoryService.Api.Entities;

namespace InventoryService.Api.Services;

public class ProductsDomainService
{
    private readonly InventoryDbContext _db;

    public ProductsDomainService(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task<Product> CreateAsync(Product product)
    {
        product.Id = Guid.NewGuid();
        
        _db.Products.Add(product);

        await _db.SaveChangesAsync();

        return product;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _db.Products.ToListAsync();
    }
}
