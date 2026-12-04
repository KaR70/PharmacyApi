namespace PharmacyApi.Contracts.Product;

public record InventoryDashboardResponse(
    decimal TotalInventoryValue,
    int TotalStock,
    int TotalProductCount,
    IEnumerable<ProductResponse> Products
);