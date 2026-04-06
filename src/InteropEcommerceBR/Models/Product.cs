namespace InteropEcommerceBR.Models;

public sealed record Product(
    int Id,
    string Name,
    decimal Price,
    string Currency,
    string Category,
    bool InStock
);
