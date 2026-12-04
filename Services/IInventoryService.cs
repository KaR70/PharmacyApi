using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.Inventory;
using PharmacyApi.Contracts.InventoryTransaction;

namespace PharmacyApi.Services;

public interface IInventoryService
{
    Task<Result<IEnumerable<InventoryTransactionListResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<InventoryTransactionDetailsResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result> AdjustStockAsync(AdjustStockRequest request, CancellationToken cancellationToken = default);
    Task<Result> SellAsync(SellRequest request, CancellationToken cancellationToken = default);
}