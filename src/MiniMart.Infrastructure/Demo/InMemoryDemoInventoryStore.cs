using MiniMart.Application.Demo;

namespace MiniMart.Infrastructure.Demo;

internal sealed class InMemoryDemoInventoryStore : IDemoInventoryStore
{
    private readonly Lock _syncRoot = new();
    private readonly List<DemoProductDto> _products = [];
    private readonly List<string> _categories = [];
    private readonly List<DemoSupplierDto> _suppliers = [];
    private readonly List<DemoStockMovementDto> _movements = [];
    private readonly List<DemoCartItemDto> _cartItems = [];
    private readonly Dictionary<string, int> _skuCountersByPrefix = new(StringComparer.OrdinalIgnoreCase);
    private int _todaysSales;

    public IReadOnlyCollection<DemoProductDto> GetProducts()
    {
        lock (_syncRoot)
        {
            return _products.ToArray();
        }
    }

    public IReadOnlyCollection<string> GetCategories()
    {
        lock (_syncRoot)
        {
            return _categories.ToArray();
        }
    }

    public IReadOnlyCollection<DemoSupplierDto> GetSuppliers()
    {
        lock (_syncRoot)
        {
            return _suppliers.ToArray();
        }
    }

    public IReadOnlyCollection<DemoStockMovementDto> GetStockMovements()
    {
        lock (_syncRoot)
        {
            return _movements.ToArray();
        }
    }

    public IReadOnlyCollection<DemoCartItemDto> GetCartItems()
    {
        lock (_syncRoot)
        {
            return _cartItems.ToArray();
        }
    }

    public int GetTodaysSales()
    {
        lock (_syncRoot)
        {
            return _todaysSales;
        }
    }

    public string GetNextSkuPreview(string category)
    {
        lock (_syncRoot)
        {
            var prefix = CreateSkuPrefix(category);
            var nextNumber = _skuCountersByPrefix.GetValueOrDefault(prefix) + 1;

            return FormatSku(prefix, nextNumber);
        }
    }

    public DemoProductDto AddProduct(DemoProductCreateDto product)
    {
        lock (_syncRoot)
        {
            var category = product.Category.Trim();
            var prefix = CreateSkuPrefix(category);
            var nextNumber = _skuCountersByPrefix.GetValueOrDefault(prefix) + 1;
            var sku = FormatSku(prefix, nextNumber);
            _skuCountersByPrefix[prefix] = nextNumber;

            if (!_categories.Contains(category, StringComparer.OrdinalIgnoreCase))
            {
                _categories.Add(category);
                _categories.Sort(StringComparer.OrdinalIgnoreCase);
            }

            var addedProduct = new DemoProductDto(
                sku,
                product.Name.Trim(),
                category,
                product.Price,
                product.QuantityOnHand,
                product.ReorderLevel,
                product.Supplier.Trim());

            _products.Insert(0, addedProduct);

            if (product.QuantityOnHand != 0)
            {
                _movements.Insert(0, new DemoStockMovementDto(
                    product.Name.Trim(),
                    "Opening stock",
                    product.QuantityOnHand,
                    DateTimeOffset.Now,
                    "Created from product setup"));
            }

            return addedProduct;
        }
    }

    public void AddSupplier(DemoSupplierCreateDto supplier)
    {
        lock (_syncRoot)
        {
            _suppliers.Insert(0, new DemoSupplierDto(
                supplier.Name.Trim(),
                supplier.Category.Trim(),
                supplier.Contact.Trim(),
                string.IsNullOrWhiteSpace(supplier.Phone) ? "Active" : $"Phone {supplier.Phone.Trim()}"));
        }
    }

    public void AdjustStock(DemoStockAdjustmentDto adjustment)
    {
        lock (_syncRoot)
        {
            var productIndex = _products.FindIndex(product =>
                string.Equals(product.Name, adjustment.ProductName, StringComparison.OrdinalIgnoreCase));

            if (productIndex >= 0)
            {
                var product = _products[productIndex];
                var quantityOnHand = Math.Max(0, product.QuantityOnHand + adjustment.Quantity);
                _products[productIndex] = product with { QuantityOnHand = quantityOnHand };
            }

            _movements.Insert(0, new DemoStockMovementDto(
                adjustment.ProductName.Trim(),
                adjustment.MovementType.Trim(),
                adjustment.Quantity,
                DateTimeOffset.Now,
                FormatMovementNotes(adjustment.Reference, adjustment.Notes)));
        }
    }

    public void CompleteSale()
    {
        lock (_syncRoot)
        {
            var total = 0;

            foreach (var item in _cartItems)
            {
                total += item.Quantity * item.UnitPrice;
                var productIndex = _products.FindIndex(product =>
                    string.Equals(product.Name, item.ProductName, StringComparison.OrdinalIgnoreCase));

                if (productIndex < 0)
                {
                    continue;
                }

                var product = _products[productIndex];
                _products[productIndex] = product with
                {
                    QuantityOnHand = Math.Max(0, product.QuantityOnHand - item.Quantity)
                };

                _movements.Insert(0, new DemoStockMovementDto(
                    item.ProductName,
                    "POS sale",
                    -item.Quantity,
                    DateTimeOffset.Now,
                    "Checkout completed"));
            }

            _todaysSales += (int)Math.Round(total * 1.07m, MidpointRounding.AwayFromZero);
        }
    }

    private static string FormatMovementNotes(string reference, string notes)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return notes.Trim();
        }

        if (string.IsNullOrWhiteSpace(notes))
        {
            return reference.Trim();
        }

        return $"{reference.Trim()} - {notes.Trim()}";
    }

    private static string FormatSku(string prefix, int sequence)
    {
        return $"SKU-{prefix}-{sequence:000}";
    }

    private static string CreateSkuPrefix(string category)
    {
        var words = category
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(word => new string(word.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant())
            .Where(word => word.Length > 0)
            .ToArray();

        var prefix = words.Length switch
        {
            0 => "CAT",
            1 => words[0][..Math.Min(words[0].Length, 6)],
            _ => string.Concat(words.Select(word => word[0]))[..Math.Min(words.Length, 6)]
        };

        return prefix.PadRight(3, 'X');
    }
}
