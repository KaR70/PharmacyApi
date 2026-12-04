using Mapster;
using Microsoft.EntityFrameworkCore;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.AdjustmentReason;
using PharmacyApi.Contracts.Company;
using PharmacyApi.Contracts.ProductType;
using PharmacyApi.Contracts.UnitOfMeasurement;
using PharmacyApi.DataBase;
using PharmacyApi.Entities;
using PharmacyApi.Errors;

namespace PharmacyApi.Services;

public class LookupService(ApplicationDbContext context) : ILookupService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<IEnumerable<ProductTypeResponse>>> GetAllProductTypesAsync(CancellationToken cancellationToken = default)
    {
        var productTypes = await _context.ProductTypes
            .AsNoTracking()
            .ProjectToType<ProductTypeResponse>()
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<ProductTypeResponse>>(productTypes);
    }

    public async Task<Result> CreateProductTypeAsync(ProductTypeRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();

        var IsExists = await _context.ProductTypes.AnyAsync(x => x.Name == trimmedName, cancellationToken);

        if(IsExists)
            return Result.Failure(ProductTypeErrors.DuplicatedProductType);

        var productType = new ProductType
        {
            Name = trimmedName
        };

        _context.Add(productType);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateProductTypeAsync(int id, ProductTypeRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();

        var IsExistintTitle = await _context.ProductTypes.AnyAsync(x => x.Name == trimmedName && x.Id != id, cancellationToken);

        if(IsExistintTitle)
            return Result.Failure(ProductTypeErrors.DuplicatedProductType);
        
        if(await _context.ProductTypes.FindAsync(id, cancellationToken) is not { } productType)
            return Result.Failure(ProductTypeErrors.NotFound);

        productType.Name = trimmedName;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteProductTypeAsync(int id, CancellationToken cancellationToken = default)
    {
        if(await _context.ProductTypes.FindAsync(id, cancellationToken) is not { } productType)
            return Result.Failure(ProductTypeErrors.NotFound);

        productType.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }


    public async Task<Result<IEnumerable<CompanyResponse>>> GetAllCompaniesAsync(CancellationToken cancellationToken = default)
    {
        var companies = await _context.Companies
            .AsNoTracking()
            .Select(x => new CompanyResponse(
                x.Id,
                x.Name,
                x.Phone,
                x.Address
            ))
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<CompanyResponse>>(companies);
    }

    public async Task<Result> CreateCompanyAsync(CompanyRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();

        var isExists = await _context.Companies.AnyAsync(x => x.Name == trimmedName, cancellationToken);

        if(isExists)
            return Result.Failure(CompanyErrors.DuplicatedCompany);

        var company = new Company
        {
            Name = trimmedName,
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim()
        };

        _context.Companies.Add(company);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateCompanyAsync(int id, CompanyRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();

        var isExistingTitle = await _context.Companies.AnyAsync(x => x.Name == trimmedName && x.Id != id, cancellationToken);

        if(isExistingTitle)
            return Result.Failure(CompanyErrors.DuplicatedCompany);

        if(await _context.Companies.FindAsync(id, cancellationToken) is not { } company)
            return Result.Failure(CompanyErrors.NotFound);

        company.Name = trimmedName;
        company.Phone = request.Phone?.Trim();
        company.Address = request.Address?.Trim(); 

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteCompanyAsync(int id, CancellationToken cancellationToken = default)
    {
        if(await _context.Companies.FindAsync(id, cancellationToken) is not { } company)
            return Result.Failure(CompanyErrors.NotFound);

        company.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }


    public async Task<Result<IEnumerable<UnitOfMeasurementResponse>>> GetUnitsOfMeasurementAsync(CancellationToken cancellationToken)
    {
        var unitsOfMeasurement = await _context.UnitOfMeasurements
            .AsNoTracking()
            .Select(x => new UnitOfMeasurementResponse(
                x.Id,
                x.Name
            ))
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<UnitOfMeasurementResponse>>(unitsOfMeasurement);
    }

    public async Task<Result> CreateUnitOfMeasurementAsync(UnitOfMeasurementRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();

        var isExists = await _context.UnitOfMeasurements.AnyAsync(x => x.Name == trimmedName, cancellationToken);

        if(isExists)
            return Result.Failure(UnitOfMeasurementErrors.DuplicatedUnitOfMeasurement);

        var unitOfMeasurement = new UnitOfMeasurement
        {
            Name = trimmedName
        };

        _context.UnitOfMeasurements.Add(unitOfMeasurement);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateUnitOfMeasurementAsync(int id, UnitOfMeasurementRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();

        var isExistingTitle = await _context.UnitOfMeasurements.AnyAsync(x => x.Name == trimmedName && x.Id != id, cancellationToken);

        if(isExistingTitle)
            return Result.Failure(UnitOfMeasurementErrors.DuplicatedUnitOfMeasurement);

        if(await _context.UnitOfMeasurements.FindAsync(id, cancellationToken) is not { } unitOfMeasurement)
            return Result.Failure(UnitOfMeasurementErrors.NotFound);

        unitOfMeasurement.Name = trimmedName;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteUnitOfMeasurementAsync(int id, CancellationToken cancellationToken = default)
    {
        if(await _context.UnitOfMeasurements.FindAsync(id, cancellationToken) is not { } unitOfMeasurement)
            return Result.Failure(UnitOfMeasurementErrors.NotFound);

        unitOfMeasurement.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<AdjustmentReasonResponse>>> GetAllAdjustmentReasonAsync(CancellationToken cancellationToken = default)
    {
        var adjustmentReasons = await _context.AdjustmentReasons
            .AsNoTracking()
            .ProjectToType<AdjustmentReasonResponse>()
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<AdjustmentReasonResponse>>(adjustmentReasons);
    }

}