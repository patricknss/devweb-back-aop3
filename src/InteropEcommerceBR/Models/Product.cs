namespace InteropEcommerceBR.Models;

public record Product(
    int Id,
    string Name,
    decimal Price,
    string Currency,
    string Category,
    bool InStock
);
