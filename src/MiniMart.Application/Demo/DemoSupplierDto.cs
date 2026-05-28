namespace MiniMart.Application.Demo;

public sealed record DemoSupplierDto(
    string Name,
    string Category,
    string Contact,
    string Status);

public sealed record DemoSupplierCreateDto(
    string Name,
    string Category,
    string Contact,
    string Phone);
