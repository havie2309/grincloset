using Microsoft.EntityFrameworkCore;
using Skinet.Api.Models;

namespace Skinet.Api.Data;

public static class CatalogSync
{
    public static async Task SyncAsync(AppDbContext db)
    {
        var catalog = CatalogData.Products;
        var existing = await db.Products.ToDictionaryAsync(p => p.Id);
        var validIds = catalog.Select(p => p.Id).ToHashSet();

        foreach (var seed in catalog)
        {
            if (existing.TryGetValue(seed.Id, out var product))
            {
                product.Name = seed.Name;
                product.Brand = seed.Brand;
                product.Category = ProductCategories.Normalize(seed.Category);
                product.Description = seed.Description;
                product.Price = seed.Price;
                product.StockQuantity = seed.StockQuantity;
                product.ImageUrl = seed.ImageUrl;
                product.WorkflowStatus = ProductWorkflowStatus.Live;
                product.SubmittedByEmail = null;
            }
            else
            {
                db.Products.Add(new Product
                {
                    Id = seed.Id,
                    Name = seed.Name,
                    Brand = seed.Brand,
                    Category = ProductCategories.Normalize(seed.Category),
                    Description = seed.Description,
                    Price = seed.Price,
                    StockQuantity = seed.StockQuantity,
                    ImageUrl = seed.ImageUrl,
                    WorkflowStatus = ProductWorkflowStatus.Live,
                    SubmittedByEmail = null
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
