using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.AdjustmentReason;
using PharmacyApi.Contracts.Company;
using PharmacyApi.Contracts.ProductType;
using PharmacyApi.Contracts.UnitOfMeasurement;

namespace PharmacyApi.Services;

public interface ILookupService
{
    Task<Result<IEnumerable<ProductTypeResponse>>> GetAllProductTypesAsync(CancellationToken cancellationToken = default);
    Task<Result> CreateProductTypeAsync(ProductTypeRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateProductTypeAsync(int id, ProductTypeRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteProductTypeAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<CompanyResponse>>> GetAllCompaniesAsync(CancellationToken cancellationToken = default);
    Task<Result> CreateCompanyAsync(CompanyRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateCompanyAsync(int id, CompanyRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteCompanyAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<UnitOfMeasurementResponse>>> GetUnitsOfMeasurementAsync(CancellationToken cancellationToken);
    Task<Result> CreateUnitOfMeasurementAsync(UnitOfMeasurementRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateUnitOfMeasurementAsync(int id, UnitOfMeasurementRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteUnitOfMeasurementAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<AdjustmentReasonResponse>>> GetAllAdjustmentReasonAsync(CancellationToken cancellationToken = default);
}