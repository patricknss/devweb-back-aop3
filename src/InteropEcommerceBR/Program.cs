using InteropEcommerceBR.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CatalogService>();

WebApplication app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet(
    "/api/v1/products/featured",
    (CatalogService catalogService) =>
        Results.Ok(ApiEnvelope.Create("products-service", catalogService.GetFeaturedProducts(), DateTimeOffset.UtcNow))
);

app.MapGet(
    "/api/v1/inventory/summary",
    (CatalogService catalogService) =>
        Results.Ok(ApiEnvelope.Create("inventory-service", catalogService.GetInventorySummary()))
);

app.MapGet(
    "/api/v1/pricing/summary",
    (CatalogService catalogService) =>
        Results.Ok(ApiEnvelope.Create("pricing-service", catalogService.GetPricingSummary()))
);

app.Run();

public static class ApiEnvelope
{
    public static ApiResponse<TData> Create<TData>(string source, TData data, DateTimeOffset? generatedAt = null)
    {
        return new ApiResponse<TData>(source, data, generatedAt);
    }
}

public sealed record ApiResponse<T>(string Source, T Data, DateTimeOffset? GeneratedAt);
