using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.ProductBatch;

namespace PharmacyApi.Services;

public interface IProductBatchService
{
    Task<Result> AddAsync(AddBatchRequest request, CancellationToken cancellationToken = default);
}