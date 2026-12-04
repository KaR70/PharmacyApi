using Mapster;
using Microsoft.EntityFrameworkCore;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.Product;
using PharmacyApi.DataBase;
using PharmacyApi.Entities;
using PharmacyApi.Errors;

namespace PharmacyApi.Services;

public class ProductService(ApplicationDbContext context) : IProductService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var products =  await _context.Products
            .Where(x => x.ProductType.IsActive && x.UnitOfMeasurement.IsActive && x.Company.IsActive)
            .AsNoTracking()
            .ProjectToType<ProductResponse>()
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<ProductResponse>>(products);
    }

    public async Task<Result<ProductResponse>> GetAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .Where(x => x.Id == id && x.ProductType.IsActive && x.UnitOfMeasurement.IsActive && x.Company.IsActive)
            .AsNoTracking()
            .ProjectToType<ProductResponse>()
            .SingleOrDefaultAsync(cancellationToken);

        if(product is null)
            return Result.Failure<ProductResponse>(ProductErrors.NotFound);

        return Result.Success(product);
    }

    public async Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        var trimmedName = request.Name.Trim();
        var trimmedBarcode = request.Barcode.Trim();

        var isExistingName = await _context.Products.AnyAsync(x => x.Name == trimmedName, cancellationToken);

        if(isExistingName)
            return Result.Failure<ProductResponse>(ProductErrors.DuplicatedProduct);

        var barcodeExists = await _context.Products.AnyAsync(x => x.Barcode == trimmedBarcode, cancellationToken);

        if(barcodeExists)
            return Result.Failure<ProductResponse>(ProductErrors.DuplicatedBarcode);

        if(!await _context.ProductTypes.AnyAsync(x => x.Id == request.ProductTypeId, cancellationToken))
            return Result.Failure<ProductResponse>(ProductTypeErrors.NotFound);
        
        if(!await _context.Companies.AnyAsync(x => x.Id == request.CompanyId, cancellationToken))
            return Result.Failure<ProductResponse>(CompanyErrors.NotFound);
        
        // TODO: fix the spelling of Measurement
        if(!await _context.UnitOfMeasurements.AnyAsync(x => x.Id == request.UnitOfMeasurementId, cancellationToken))
            return Result.Failure<ProductResponse>(UnitOfMeasurementErrors.NotFound);

        var product = request.Adapt<Product>();

        product.Name = trimmedName;
        product.Barcode = trimmedBarcode;
        product.ScientificName = request.ScientificName.Trim();
        product.Description = request.Description?.Trim();
        
        var productBatch = new ProductBatch
        {
            ExpireDate = request.ExpireDate,
            Quantity = request.StockQuantity,
            ProductionDate = request.ProductionDate
        };

        product.Batches.Add(productBatch);

        _context.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        var response = await _context.Products
            .Where(x => x.Id == product.Id)
            .AsNoTracking()
            .ProjectToType<ProductResponse>()
            .FirstAsync(cancellationToken);

        return Result.Success(response);
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if(await _context.Products.FindAsync(id, cancellationToken) is not { } product)
            return Result.Failure(ProductErrors.NotFound);

        product.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<ProductQuickLookupResponse>>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var trimmedSearch = searchTerm?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(trimmedSearch))
            return Result.Success(Enumerable.Empty<ProductQuickLookupResponse>());

        var products = await _context.Products
            .Where(x => x.ProductType.IsActive && x.UnitOfMeasurement.IsActive && x.Company.IsActive)
            .Where(x => 
                x.Name.Contains(trimmedSearch) ||
                x.ScientificName.Contains(trimmedSearch) ||
                x.Barcode == trimmedSearch)
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Take(10)
            .ProjectToType<ProductQuickLookupResponse>()
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<ProductQuickLookupResponse>>(products);
    }

    public async Task<Result<InventoryDashboardResponse>> GetInventoryDashboardAsync(CancellationToken cancellationToken = default)
    {
        var query = _context.Products
            .Where(x => x.ProductType.IsActive && x.UnitOfMeasurement.IsActive && x.Company.IsActive)
            .AsNoTracking();

        var stats = await query
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalValue = g.Sum(x => x.StockQuantity * x.BuyingPrice),
                TotalStock = g.Sum(x => x.StockQuantity),
                TotalCount = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        decimal totalInventoryValue = stats?.TotalValue ?? 0;
        var totalStock = stats?.TotalStock ?? 0;
        var totalProductCount = stats?.TotalCount ?? 0;

        var products = await query
            .ProjectToType<ProductResponse>()
            .ToListAsync(cancellationToken);

        var inventoryDashboardResponse = new InventoryDashboardResponse(
            totalInventoryValue,
            totalStock,
            totalProductCount,
            products
        );

        return Result.Success(inventoryDashboardResponse);
    }
}