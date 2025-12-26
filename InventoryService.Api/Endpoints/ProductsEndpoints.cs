using InventoryService.Api.DTOs;
using InventoryService.Api.Entities;
using InventoryService.Api.Services;

namespace InventoryService.Api.Endpoints;

public static class ProductsEndpoints
{
    public static void MapProductsEndpoints(this WebApplication app)
    {
        const string apiVersion = "/api/v1";

        app.MapPost($"{apiVersion}/products", async (
            CreateProductRequest request,
            ProductsDomainService service) =>
        {
            var product = new Product
            {
                Name = request.Name,
                AvailableStock = request.AvailableStock
            };

            var created = await service.CreateAsync(product);

            return Results.Created(
                $"{apiVersion}/products/{created.Id}",
                new ProductResponse(
                    created.Id,
                    created.Name,
                    created.AvailableStock
                )
            );
        });

        app.MapGet($"{apiVersion}/products", async (
            ProductsDomainService service) =>
        {
            var products = await service.GetAllAsync();

            var response = products.Select(p => new ProductResponse(
                p.Id,
                p.Name,
                p.AvailableStock
            ));

            return Results.Ok(response);
        });
    }
}
