using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MiniMart.Application.Common;
using MiniMart.Application.Demo;

namespace MiniMart.Web.Controllers;

public sealed class ProductsController(IDemoInventoryStore demoStore) : Controller
{
    public IActionResult Index()
    {
        var products = demoStore.GetProducts()
            .Select(product => new ProductRow(
                product.Sku,
                product.Name,
                product.Category,
                MoneyFormatter.FormatMmk(product.Price),
                product.QuantityOnHand,
                product.QuantityOnHand <= product.ReorderLevel ? "Low stock" : "In stock"));

        return View(products);
    }

    public IActionResult Create()
    {
        PopulateCreateViewData();

        return View(new ProductCreateForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProductCreateForm form)
    {
        if (!ModelState.IsValid)
        {
            PopulateCreateViewData(form.Category);

            return View(form);
        }

        var product = demoStore.AddProduct(new DemoProductCreateDto(
            form.Name,
            form.Category,
            form.Price!.Value,
            form.QuantityOnHand!.Value,
            form.ReorderLevel!.Value,
            form.Supplier));

        TempData["StatusMessage"] = $"{form.Name} was added to the catalog with SKU {product.Sku}.";

        return RedirectToAction(nameof(Index));
    }

    private void PopulateCreateViewData(string? selectedCategory = null)
    {
        var categories = demoStore.GetCategories().ToArray();
        var categoryForPreview = selectedCategory ?? categories.FirstOrDefault() ?? string.Empty;

        ViewBag.Categories = categories;
        ViewBag.SkuPreview = string.IsNullOrWhiteSpace(categoryForPreview)
            ? string.Empty
            : demoStore.GetNextSkuPreview(categoryForPreview);
        ViewBag.SkuPreviewsByCategory = categories.ToDictionary(
            category => category,
            demoStore.GetNextSkuPreview,
            StringComparer.OrdinalIgnoreCase);
    }

    public sealed record ProductRow(
        string Sku,
        string Name,
        string Category,
        string Price,
        int QuantityOnHand,
        string Status);

    public sealed class ProductCreateForm
    {
        [Required(ErrorMessage = "Product name is mandatory.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is mandatory.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is mandatory.")]
        [Range(1, int.MaxValue, ErrorMessage = "Price must be at least 1 MMK.")]
        public int? Price { get; set; }

        [Required(ErrorMessage = "Quantity on hand is mandatory.")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity on hand cannot be negative.")]
        public int? QuantityOnHand { get; set; }

        [Required(ErrorMessage = "Reorder level is mandatory.")]
        [Range(0, int.MaxValue, ErrorMessage = "Reorder level cannot be negative.")]
        public int? ReorderLevel { get; set; }

        public string Supplier { get; set; } = string.Empty;
    }
}
