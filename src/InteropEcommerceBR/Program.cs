using InteropEcommerceBR.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CatalogService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/v1/products/featured", (CatalogService catalogService) =>
{
    return Results.Ok(new
    {
        source = "products-service",
        generatedAt = DateTimeOffset.UtcNow,
        data = catalogService.GetFeaturedProducts()
    });
});

app.MapGet("/api/v1/inventory/summary", (CatalogService catalogService) =>
{
    return Results.Ok(new
    {
        source = "inventory-service",
        data = catalogService.GetInventorySummary()
    });
});

app.MapGet("/api/v1/pricing/summary", (CatalogService catalogService) =>
{
    return Results.Ok(new
    {
        source = "pricing-service",
        data = catalogService.GetPricingSummary()
    });
});

app.Run();
