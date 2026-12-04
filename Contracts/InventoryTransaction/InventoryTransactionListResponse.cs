namespace PharmacyApi.Contracts.InventoryTransaction;

public record InventoryTransactionListResponse(
    int Id,
    string ProductName,
    int Quantity,
    string TransactionType,
    string CreatedBy,
    DateTime CreatedAt
);