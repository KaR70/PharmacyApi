namespace PharmacyApi.Contracts.Product;

public record ProductQuickLookupResponse(
    int Id,
    string Name,
    int StockQuantity
);