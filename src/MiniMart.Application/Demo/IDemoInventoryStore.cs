namespace MiniMart.Application.Demo;

public interface IDemoInventoryStore
{
    IReadOnlyCollection<DemoProductDto> GetProducts();

    IReadOnlyCollection<string> GetCategories();

    IReadOnlyCollection<DemoSupplierDto> GetSuppliers();

    IReadOnlyCollection<DemoStockMovementDto> GetStockMovements();

    IReadOnlyCollection<DemoCartItemDto> GetCartItems();

    int GetTodaysSales();

    string GetNextSkuPreview(string category);

    DemoProductDto AddProduct(DemoProductCreateDto product);

    void AddSupplier(DemoSupplierCreateDto supplier);

    void AdjustStock(DemoStockAdjustmentDto adjustment);

    void CompleteSale();
}
