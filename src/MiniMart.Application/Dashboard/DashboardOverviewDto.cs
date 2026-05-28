namespace MiniMart.Application.Dashboard;

public sealed record DashboardOverviewDto(
    int InventoryValue,
    int TotalProducts,
    int LowStockCount,
    int TodaysSales,
    IReadOnlyList<DashboardMetricDto> Metrics,
    IReadOnlyList<LowStockAlertDto> LowStockAlerts,
    IReadOnlyList<RecentStockMovementDto> RecentStockMovements,
    IReadOnlyList<QuickActionDto> QuickActions);

public sealed record DashboardMetricDto(
    string Label,
    string Value,
    string Detail,
    string Tone);

public sealed record LowStockAlertDto(
    string ProductName,
    string Sku,
    int QuantityOnHand,
    int ReorderLevel,
    string SupplierName);

public sealed record RecentStockMovementDto(
    string ProductName,
    string MovementType,
    int Quantity,
    DateTimeOffset OccurredAt,
    string Notes);

public sealed record QuickActionDto(
    string Label,
    string Controller,
    string Action,
    string Icon,
    string Description);
