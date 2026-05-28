using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MiniMart.Application.Demo;

namespace MiniMart.Web.Controllers;

public sealed class SuppliersController(IDemoInventoryStore demoStore) : Controller
{
    public IActionResult Index()
    {
        return View(demoStore.GetSuppliers()
            .Select(supplier => new SupplierRow(
                supplier.Name,
                supplier.Category,
                supplier.Contact,
                supplier.Status)));
    }

    public IActionResult Create()
    {
        return View(new SupplierCreateForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SupplierCreateForm form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        demoStore.AddSupplier(new DemoSupplierCreateDto(
            form.Name,
            form.Category,
            form.Contact,
            form.Phone));

        TempData["StatusMessage"] = $"{form.Name} was added to the supplier list.";

        return RedirectToAction(nameof(Index));
    }

    public sealed record SupplierRow(
        string Name,
        string Category,
        string Contact,
        string Status);

    public sealed class SupplierCreateForm
    {
        [Required(ErrorMessage = "Supplier name is mandatory.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is mandatory.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact email is mandatory.")]
        [EmailAddress(ErrorMessage = "Enter a valid contact email.")]
        public string Contact { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
    }
}
