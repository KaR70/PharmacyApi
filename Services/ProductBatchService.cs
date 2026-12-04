using Mapster;
using Microsoft.EntityFrameworkCore;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.ProductBatch;
using PharmacyApi.DataBase;
using PharmacyApi.Entities;
using PharmacyApi.Enums;
using PharmacyApi.Errors;

namespace PharmacyApi.Services;

public class ProductBatchService(ApplicationDbContext context) : IProductBatchService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result> AddAsync(AddBatchRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .Where(x => x.ProductType.IsActive && x.UnitOfMeasurement.IsActive && x.Company.IsActive)
            .FirstOrDefaultAsync(x => x.Id == request.ProductId, cancellationToken);

        if (product is null)
            return Result.Failure(ProductErrors.NotFound);
        
        var productBatch = request.Adapt<ProductBatch>();
        
        _context.ProductBatches.Add(productBatch);
        
        product.StockQuantity += request.Quantity;

        var transaction = new InventoryTransaction
        {
            Quantity = request.Quantity,
            Type = InventoryTransactionType.Purchase,
            ProductBatch = productBatch,
            ProductId = product.Id
        };

        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}