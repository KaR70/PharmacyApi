namespace PharmacyApi.Contracts.InventoryTransaction;

public record PurchaseRequest(
    string? Supplier,
    string? Note,
    decimal PaidAmount,
    DateOnly PurchaseDate,
    DateOnly DueDate,
    IList<PurchaseItemRequest> Items
);