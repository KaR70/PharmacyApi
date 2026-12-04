using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.Product;

namespace PharmacyApi.Services;

public interface IProductService
{
    Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<ProductResponse>> GetAsync(int id, CancellationToken cancellationToken);
    Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<InventoryDashboardResponse>> GetInventoryDashboardAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ProductQuickLookupResponse>>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}