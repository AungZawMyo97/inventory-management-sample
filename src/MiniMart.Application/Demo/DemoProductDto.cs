namespace MiniMart.Application.Demo;

public sealed record DemoProductDto(
    string Sku,
    string Name,
    string Category,
    int Price,
    int QuantityOnHand,
    int ReorderLevel,
    string Supplier);

public sealed record DemoProductCreateDto(
    string Name,
    string Category,
    int Price,
    int QuantityOnHand,
    int ReorderLevel,
    string Supplier);
