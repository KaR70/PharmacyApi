namespace PharmacyApi.Contracts.InventoryTransaction;

public record PurchaseItemRequest(
    int Id,
    int Count,
    decimal BuyingPrice,
    decimal SellingPrice,
    DateOnly ExpireDate
);