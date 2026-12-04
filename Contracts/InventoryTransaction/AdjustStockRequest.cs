using PharmacyApi.Entities;
using PharmacyApi.Enums;

namespace PharmacyApi.Contracts.Inventory;

public record AdjustStockRequest(
    int ProductId,
    int ProductBatchId,
    int ReasonId,
    int AmountToBeAdjusted,
    StockAdjustmentType AdjustmentType,
    string? Notes
);