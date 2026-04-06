using InteropEcommerceBR.Models;

namespace InteropEcommerceBR.Services;

public class CatalogService
{
    private static readonly List<Product> Products =
    [
        new(1, "Notebook Titan X", 6299.90m, "BRL", "Informática", true),
        new(2, "Smartphone Aurora 5G", 2499.00m, "BRL", "Telefonia", true),
        new(3, "Fone Bluetooth Pulse", 399.99m, "BRL", "Áudio", false),
        new(4, "Smart TV 55\" Vision", 3199.50m, "BRL", "TV e Vídeo", true)
    ];

    public IEnumerable<Product> GetFeaturedProducts() => Products.Take(3);

    public object GetInventorySummary()
    {
        var inStock = Products.Count(p => p.InStock);
        var outOfStock = Products.Count - inStock;

        return new
        {
            total = Products.Count,
            inStock,
            outOfStock,
            updatedAt = DateTimeOffset.UtcNow
        };
    }

    public object GetPricingSummary()
    {
        var min = Products.Min(p => p.Price);
        var max = Products.Max(p => p.Price);
        var average = Math.Round(Products.Average(p => p.Price), 2);

        return new
        {
            currency = "BRL",
            min,
            max,
            average,
            updatedAt = DateTimeOffset.UtcNow
        };
    }
}
