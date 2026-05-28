using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MiniMart.Application.Demo;

namespace MiniMart.Web.Controllers;

public sealed class InventoryController(IDemoInventoryStore demoStore) : Controller
{
    public IActionResult Index()
    {
        var movements = demoStore.GetStockMovements()
            .Select(movement => new StockMovementRow(
                movement.ProductName,
                movement.MovementType,
                movement.Quantity,
                movement.OccurredAt.ToLocalTime().ToString("MMM d, h:mm tt"),
                movement.Notes));

        return View(movements);
    }

    public IActionResult Adjust(string? productName, string? movementType, int? quantity, string? notes)
    {
        var products = demoStore.GetProducts().Select(product => product.Name).ToArray();
        ViewBag.Products = products;

        return View(new StockAdjustmentForm
        {
            ProductName = productName ?? products.FirstOrDefault() ?? string.Empty,
            MovementType = movementType ?? string.Empty,
            Quantity = quantity,
            Reference = string.Empty,
            Notes = notes ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Adjust(StockAdjustmentForm form)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Products = demoStore.GetProducts().Select(product => product.Name).ToArray();

            return View(form);
        }

        demoStore.AdjustStock(new DemoStockAdjustmentDto(
            form.ProductName,
            form.MovementType,
            form.Quantity!.Value,
            form.Reference,
            form.Notes));

        TempData["StatusMessage"] = $"Recorded {form.MovementType} for {form.ProductName}.";

        return RedirectToAction(nameof(Index));
    }

    public sealed record StockMovementRow(
        string ProductName,
        string MovementType,
        int Quantity,
        string OccurredAt,
        string Notes);

    public sealed class StockAdjustmentForm
    {
        [Required(ErrorMessage = "Product is mandatory.")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adjustment type is mandatory.")]
        public string MovementType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantity is mandatory.")]
        public int? Quantity { get; set; }

        public string Reference { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
    }
}
