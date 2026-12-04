using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.Inventory;
using PharmacyApi.Contracts.InventoryTransaction;
using PharmacyApi.Contracts.Product;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IProductService productService, IInventoryService inventoryService) : ControllerBase
{
    private readonly IProductService _productService = productService;
    private readonly IInventoryService _inventoryService = inventoryService;

    /// <summary>Lists inventory transactions ordered from newest to oldest.</summary>
    /// <remarks>
    /// Example response:
    /// <code>
    /// [
    ///   { 
    ///     "id": 53, 
    ///     "productName": "Paracetamol 500mg", 
    ///     "quantity": 2, 
    ///     "transactionType": "Sale", 
    ///     "createdBy": "admin", 
    ///     "createdAt": "2026-11-30T10:15:00Z" 
    ///   }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("")]
    [ProducesResponseType(typeof(IEnumerable<InventoryTransactionListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetAllAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Gets detailed information for one inventory transaction.</summary>
    /// <param name="id">The unique inventory transaction identifier.</param>
    /// <remarks>
    /// Example response:
    /// <code>
    /// { 
    ///     "id": 53, 
    ///     "productId": 101, 
    ///     "productName": "Paracetamol 500mg", 
    ///     "barcode": "6290000001012", 
    ///     "quantity": 2, 
    ///     "type": "Sale", 
    ///     "referenceNumber": "SALE-20261130-A1B2C3", 
    ///     "productBatchId": 44, 
    ///     "adjustmentReasonName": null, 
    ///     "batchExpireDate": "2027-12-31", 
    ///     "notes": "Sale of 2 units from batch 44", 
    ///     "createdBy": "admin", 
    ///     "createdAt": "2026-11-30T10:15:00Z" 
    /// }
    /// </code>
    /// </remarks>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(InventoryTransactionDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetByIdAsync(id, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Gets inventory totals and product-level dashboard information.</summary>
    /// <remarks>
    /// Example response:
    /// <code>
    /// { 
    ///     "totalInventoryValue": 225.00, 
    ///     "totalStock": 98, 
    ///     "totalProductCount": 1, 
    ///     "products": 
    ///     [
    ///         { 
    ///             "id": 101, 
///                 "batchId": 44, 
///                 "name": "Paracetamol 500mg", 
///                 "scientificName": "Acetaminophen", 
///                 "barcode": "6290000001012", 
///                 "company": "National Pharma", 
///                 "productType": "Tablets", 
///                 "unitOfMeasurement": "Box", 
///                 "description": "Pain reliever", 
///                 "buyingPrice": 2.25, 
///                 "sellingPrice": 3.50, 
///                 "stockQuantity": 98, 
///                 "minStockLevel": 10, 
///                 "needPrescription": false, 
///                 "expireDate": "2027-12-31" 
///             }
    ///     ] 
    /// }
    /// </code>
    /// </remarks>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(InventoryDashboardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
    {
        var result = await _productService.GetInventoryDashboardAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Adds or deducts stock and records an inventory transaction.</summary>
    /// <remarks>
    /// Example input:
    /// <code>
    /// { 
    ///     "productId": 101,
    ///     "productBatchId": 44, 
    ///     "reasonId": 2, 
    ///     "amountToBeAdjusted": 12, 
    ///     "adjustmentType": 1, 
    ///     "notes": "Opening stock correction" 
    /// }
    /// </code>
    /// On success, this endpoint returns HTTP 204 with no response body.
    /// </remarks>
    [HttpPost("adjust")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AdjustStock([FromBody] AdjustStockRequest request, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.AdjustStockAsync(request, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Sells a quantity of a product identified by barcode.</summary>
    /// <remarks>
    /// Example input:
    /// <code>
    /// { 
    ///     "barcode": "6290000001012", 
    ///     "quantity": 2 
    /// }
    /// </code>
    /// On success, this endpoint returns HTTP 204 with no response body.
    /// </remarks>
    [HttpPost("sell")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Sell([FromBody] SellRequest request, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.SellAsync(request, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }
}