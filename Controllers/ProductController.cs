using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.Product;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    /// <summary>Lists all active products.</summary>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// [
    ///     { 
    ///         "id": 101, 
    ///         "batchId": 44, 
    ///         "name": 
    ///         "Paracetamol 500mg", 
    ///         "scientificName": 
    ///         "Acetaminophen", 
    ///         "barcode": 
    ///         "6290000001012", 
    ///         "company": 
    ///         "National Pharma", 
    ///         "productType": 
    ///         "Tablets", 
    ///         "unitOfMeasurement": "Box", 
    ///         "description": "Pain reliever", 
    ///         "buyingPrice": 2.25, 
    ///         "sellingPrice": 3.50, 
    ///         "stockQuantity": 98, 
    ///         "minStockLevel": 10, 
    ///         "needPrescription": false, 
    ///         "expireDate": "2027-12-31" 
    ///     }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _productService.GetAllAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Gets one active product by identifier.</summary>
    /// <param name="id">The unique product identifier.</param>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// { 
    ///     "id": 101, 
    ///     "batchId": 44, 
    ///     "name": "Paracetamol 500mg", 
    ///     "scientificName": "Acetaminophen", 
    ///     "barcode": "6290000001012", 
    ///     "company": "National Pharma", 
    ///     "productType": "Tablets", 
    ///     "unitOfMeasurement": "Box", 
    ///     "description": "Pain reliever", 
    ///     "buyingPrice": 2.25, 
    ///     "sellingPrice": 3.50, 
    ///     "stockQuantity": 98, 
    ///     "minStockLevel": 10, 
    ///     "needPrescription": false, 
    ///     "expireDate": "2027-12-31" 
    /// }
    /// </code>
    /// </remarks>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetAsync(id, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Creates a product and an initial stock batch.</summary>
    /// <remarks>
    /// Example input:
    /// <code>
    /// { 
    ///     "name": "Paracetamol 500mg", 
    ///     "scientificName": "Acetaminophen", 
    ///     "barcode": "6290000001012", 
    ///     "description": "Pain reliever and fever reducer", 
    ///     "buyingPrice": 2.25, 
    ///     "sellingPrice": 3.50, 
    ///     "needPrescription": false, 
    ///     "stockQuantity": 100, 
    ///     "minStockLevel": 10, 
    ///     "productTypeId": 1, 
    ///     "companyId": 1, 
    ///     "unitOfMeasurementId": 1, 
    ///     "expireDate": "2027-12-31", 
    ///     "productionDate": "2026-11-30" 
    /// }
    /// </code>
    /// 
    /// Example response:
    /// <code>
    /// { 
    ///     "id": 101, 
    ///     "batchId": 44, 
    ///     "name": "Paracetamol 500mg", 
    ///     "scientificName": "Acetaminophen", 
    ///     "barcode": "6290000001012", 
    ///     "company": "National Pharma", 
    ///     "productType": "Tablets", 
    ///     "unitOfMeasurement": "Box", 
    ///     "description": "Pain reliever and fever reducer", 
    ///     "buyingPrice": 2.25, 
    ///     "sellingPrice": 3.50, 
    ///     "stockQuantity": 100, 
    ///     "minStockLevel": 10, 
    ///     "needPrescription": false, 
    ///     "expireDate": "2027-12-31" 
    /// }
    /// </code>
    /// </remarks>
    [HttpPost("")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] ProductRequest request, CancellationToken cancellationToken)
    {
        var result = await _productService.CreateAsync(request, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value.Id}, result.Value)
            : result.ToProblem();
    }

    /// <summary>Soft-deactivates a product.</summary>
    /// <param name="id">The unique product identifier.</param>
    /// <remarks>
    /// On success, this endpoint returns HTTP 204 with no response body.
    /// </remarks>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _productService.DeleteAsync(id, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Searches products by name, scientific name, or exact barcode.</summary>
    /// <param name="searchTerm">The text to match. Example: <c>Paracetamol</c>.</param>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// [
    ///     { 
    ///         "id": 101, 
    ///         "name": 
    ///         "Paracetamol 500mg", 
    ///         "stockQuantity": 98 
    ///     }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(IEnumerable<ProductQuickLookupResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Search([FromQuery] string searchTerm, CancellationToken cancellationToken)
    {
        var result = await _productService.SearchAsync(searchTerm, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }
}