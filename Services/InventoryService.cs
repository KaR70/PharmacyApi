using Mapster;
using Microsoft.EntityFrameworkCore;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.Inventory;
using PharmacyApi.Contracts.InventoryTransaction;
using PharmacyApi.DataBase;
using PharmacyApi.Entities;
using PharmacyApi.Enums;
using PharmacyApi.Errors;
using PharmacyApi.Extensions;

namespace PharmacyApi.Services;

public class InventoryService(ApplicationDbContext context) : IInventoryService
{
    private readonly ApplicationDbContext _context = context;


    public async Task<Result<IEnumerable<InventoryTransactionListResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var transactions = await _context.InventoryTransactions
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            { 
                x.Id,
                ProductName = x.Product.Name,
                x.Quantity,
                x.Type,
                x.AdjustmentReasonId,
                x.CreatedBy,
                x.CreatedAt
            })
            .ToListAsync(cancellationToken);
  
        var response = transactions.Select(x => new InventoryTransactionListResponse(
            x.Id,
            x.ProductName,
            x.Quantity,
            x.Type.ToArabicString(x.AdjustmentReasonId),
            x.CreatedBy,
            x.CreatedAt
        ));
   
        return Result.Success(response);
    }

    public async Task<Result<InventoryTransactionDetailsResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var transaction = await _context.InventoryTransactions
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.ProductId,
                x.Quantity,
                x.Type,
                x.AdjustmentReasonId,
                x.ReferenceNumber,
                x.ProductBatchId,
                ProductName = x.Product.Name,
                Barcode = x.Product.Barcode,
                AdjustmentReason = x.AdjustmentReason != null ? x.AdjustmentReason.Name : null,
                ExpireDate = x.ProductBatch != null ? (DateOnly?)x.ProductBatch.ExpireDate : null,
                x.Notes,
                x.CreatedAt,
                x.CreatedBy
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (transaction is null)
            return Result.Failure<InventoryTransactionDetailsResponse>(InventoryErrors.NotFound);

        var response = new InventoryTransactionDetailsResponse(
            transaction.Id,
            transaction.ProductId,
            transaction.ProductName,
            transaction.Barcode,
            transaction.Quantity,
            transaction.Type.ToArabicString(transaction.AdjustmentReasonId),
            transaction.ReferenceNumber,
            transaction.ProductBatchId,
            transaction.AdjustmentReason,
            transaction.ExpireDate,
            transaction.Notes,
            transaction.CreatedBy,
            transaction.CreatedAt
        );

        return Result.Success(response);
    }
    
    public async Task<Result> AdjustStockAsync(AdjustStockRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .Where(x => x.Company.IsActive && x.ProductType.IsActive && x.UnitOfMeasurement.IsActive)
            .Include(x => x.Batches)
            .FirstOrDefaultAsync(x => x.Id == request.ProductId, cancellationToken);

        if (product is null)
            return Result.Failure(ProductErrors.NotFound);

        var batch = product.Batches.FirstOrDefault(x => x.Id == request.ProductBatchId);

        if (batch is null)
            return Result.Failure(ProductBatcheErrors.NotFound);

        if (request.AdjustmentType == StockAdjustmentType.Addition)
        {
            product.StockQuantity += request.AmountToBeAdjusted;
            batch.Quantity += request.AmountToBeAdjusted;
        }
        else if (request.AdjustmentType == StockAdjustmentType.Deduction)
        {
            if (batch.Quantity < request.AmountToBeAdjusted)
                return Result.Failure(InventoryErrors.InsufficientStock);

            batch.Quantity -= request.AmountToBeAdjusted;
            product.StockQuantity -= request.AmountToBeAdjusted;
        }

        var transaction = request.Adapt<InventoryTransaction>();

        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> SellAsync(SellRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .Include(x => x.Batches.OrderBy(b => b.ExpireDate))
            .Where(x => x.Company.IsActive && x.ProductType.IsActive && x.UnitOfMeasurement.IsActive)
            .FirstOrDefaultAsync(x => x.Barcode.Equals(request.Barcode.Trim()), cancellationToken);

        if (product is null)
            return Result.Failure(ProductErrors.NotFound);

        if (product.StockQuantity < request.Quantity)
            return Result.Failure(InventoryErrors.InsufficientStock);

        string referenceNumber = $"SALE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

        int remaningQuantity = request.Quantity;
        var transactions = new List<InventoryTransaction>();

        foreach (var batch in product.Batches)
        {
            if (remaningQuantity == 0)
                break;

            if (batch.Quantity <= 0 || batch.ExpireDate <= DateOnly.FromDateTime(DateTime.Today))
                continue;

            int quantityTakenFromBatch = Math.Min(remaningQuantity, batch.Quantity);

            batch.Quantity -= quantityTakenFromBatch;
            remaningQuantity -= quantityTakenFromBatch;

            var transaction = new InventoryTransaction
            {
                ProductId = product.Id,
                ProductBatchId = batch.Id,
                Quantity = quantityTakenFromBatch,
                Type = InventoryTransactionType.Sell,
                ReferenceNumber = referenceNumber,
                Notes = $"Sale of {quantityTakenFromBatch} units from batch {batch.Id}"
            };

            transactions.Add(transaction);            
        }

        if (remaningQuantity > 0)
            return Result.Failure(InventoryErrors.InsufficientStock);

        product.StockQuantity -= request.Quantity;

        _context.InventoryTransactions.AddRange(transactions);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    // public async Task<Result> PurchaseAsync(PurchaseRequest request, CancellationToken cancellationToken)
    // {
    //     foreach (var item in request.Items)
    //     {
    //         var productId = await _context.Products
    //             .AsNoTracking()
    //             .Select(x => x.Id)
    //             .FirstOrDefaultAsync(x => x == item.Id, cancellationToken: cancellationToken);

    //         if(productId == 0)
    //             return Result.Failure(ProductErrors.NotFound);

    //         if(await _context.ProductBatches.FirstOrDefaultAsync(x => x.Id == item.Id && x.ExpireDate == item.ExpireDate, cancellationToken) is { } productBatch)
    //         {
    //             productBatch.Quantity += item.Count;
                
    //             var transaction = new InventoryTransaction
    //             {
                    
    //             }
    //         }
    //     }
    // }
}