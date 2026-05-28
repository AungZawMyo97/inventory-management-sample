using System.Globalization;
using MiniMart.Application.Common;
using MiniMart.Application.Dashboard;
using MiniMart.Application.Demo;

namespace MiniMart.Infrastructure.Dashboard;

internal sealed class DashboardService(IDemoInventoryStore demoStore) : IDashboardService
{
    public Task<DashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        var products = demoStore.GetProducts();
        var movements = demoStore.GetStockMovements();
        var inventoryValue = products.Sum(product => product.Price * product.QuantityOnHand);
        var lowStockAlerts = products
            .Where(product => product.QuantityOnHand <= product.ReorderLevel)
            .Select(product => new LowStockAlertDto(
                product.Name,
                product.Sku,
                product.QuantityOnHand,
                product.ReorderLevel,
                product.Supplier))
            .ToArray();

        var metrics = new[]
        {
            new DashboardMetricDto("Inventory value", MoneyFormatter.FormatMmk(inventoryValue), "Across active store stock", "success"),
            new DashboardMetricDto("Total products", products.Count.ToString(CultureInfo.InvariantCulture), "Catalog items tracked", "neutral"),
            new DashboardMetricDto("Low stock", lowStockAlerts.Length.ToString(CultureInfo.InvariantCulture), "Needs reorder attention", "warning"),
            new DashboardMetricDto("Today's sales", MoneyFormatter.FormatMmk(demoStore.GetTodaysSales()), "Updated by POS checkout", "info")
        };

        var quickActions = new[]
        {
            new QuickActionDto("Add product", "Products", "Create", "plus", "Create a catalog item"),
            new QuickActionDto("Adjust stock", "Inventory", "Adjust", "swap", "Record damage, expiry, or count fixes"),
            new QuickActionDto("New supplier", "Suppliers", "Create", "truck", "Register supplier details"),
            new QuickActionDto("Open POS", "Checkout", "Index", "cart", "Start a checkout session")
        };

        var overview = new DashboardOverviewDto(
            InventoryValue: inventoryValue,
            TotalProducts: products.Count,
            LowStockCount: lowStockAlerts.Length,
            TodaysSales: demoStore.GetTodaysSales(),
            Metrics: metrics,
            LowStockAlerts: lowStockAlerts,
            RecentStockMovements: movements
                .Select(movement => new RecentStockMovementDto(
                    movement.ProductName,
                    movement.MovementType,
                    movement.Quantity,
                    movement.OccurredAt,
                    movement.Notes))
                .ToArray(),
            QuickActions: quickActions);

        return Task.FromResult(overview);
    }

}
