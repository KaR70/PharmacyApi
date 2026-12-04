namespace PharmacyApi.Contracts.InventoryTransaction;

public record InventoryTransactionDetailsResponse(
    int Id,
    int ProductId,
    string ProductName,
    string Barcode,
    int Quantity,
    string Type,
    string? ReferenceNumber,
    int? ProductBatchId,
    string? AdjustmentReasonName,
    DateOnly? BatchExpireDate,
    string? Notes,
    string CreatedBy,
    DateTime CreatedAt
);