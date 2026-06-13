using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;

namespace ServerApp.Services;

/// <summary>
/// Copilot-assisted back-end caching layer (Activity 4).
/// Caches the product catalog in memory to reduce repeated data assembly under load.
/// </summary>
public class ProductDataService
{
    private const string CacheKey = "inventoryhub:product-list";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

    public Product[] GetProducts(IMemoryCache cache)
    {
        return cache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return BuildProductCatalog();
        })!;
    }

    private static Product[] BuildProductCatalog() =>
    [
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 1200.50,
            Stock = 25,
            Category = new Category { Id = 101, Name = "Electronics" }
        },
        new Product
        {
            Id = 2,
            Name = "Headphones",
            Price = 50.00,
            Stock = 100,
            Category = new Category { Id = 102, Name = "Accessories" }
        }
    ];
}
