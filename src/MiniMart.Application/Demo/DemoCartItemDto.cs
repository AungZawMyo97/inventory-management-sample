namespace MiniMart.Application.Demo;

public sealed record DemoCartItemDto(
    string ProductName,
    int Quantity,
    int UnitPrice);
