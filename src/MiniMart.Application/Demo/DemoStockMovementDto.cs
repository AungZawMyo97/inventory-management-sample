namespace MiniMart.Application.Demo;

public sealed record DemoStockMovementDto(
    string ProductName,
    string MovementType,
    int Quantity,
    DateTimeOffset OccurredAt,
    string Notes);

public sealed record DemoStockAdjustmentDto(
    string ProductName,
    string MovementType,
    int Quantity,
    string Reference,
    string Notes);
