using Microsoft.AspNetCore.Mvc;
using MiniMart.Application.Common;
using MiniMart.Application.Demo;

namespace MiniMart.Web.Controllers;

public sealed class CheckoutController(IDemoInventoryStore demoStore) : Controller
{
    public IActionResult Index()
    {
        var cart = demoStore.GetCartItems()
            .Select(item => new CartItemRow(
                item.ProductName,
                item.Quantity,
                MoneyFormatter.FormatMmk(item.UnitPrice),
                MoneyFormatter.FormatMmk(item.Quantity * item.UnitPrice)))
            .ToArray();

        var subtotal = demoStore.GetCartItems().Sum(item => item.Quantity * item.UnitPrice);
        var tax = (int)Math.Round(subtotal * 0.07m, MidpointRounding.AwayFromZero);

        ViewBag.Subtotal = MoneyFormatter.FormatMmk(subtotal);
        ViewBag.Tax = MoneyFormatter.FormatMmk(tax);
        ViewBag.Total = MoneyFormatter.FormatMmk(subtotal + tax);

        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CompleteSale()
    {
        if (!demoStore.GetCartItems().Any())
        {
            TempData["StatusMessage"] = "There are no cart items to complete.";

            return RedirectToAction(nameof(Index));
        }

        demoStore.CompleteSale();
        TempData["StatusMessage"] = "Sale completed and inventory quantities were updated.";

        return RedirectToAction(nameof(Index));
    }

    public sealed record CartItemRow(
        string ProductName,
        int Quantity,
        string UnitPrice,
        string LineTotal);

}
