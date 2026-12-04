using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.ProductBatch;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductBatchController(IProductBatchService productBatchService) : ControllerBase
{
    private readonly IProductBatchService _productBatchService = productBatchService;

    /// <summary>Creates an additional batch for an existing product.</summary>
    /// <remarks>
    /// Example input:
    /// <code>
    /// { 
    ///     "quantity": 100, 
    ///     "expireDate": "2027-12-31", 
    ///     "productionDate": "2026-11-30", 
    ///     "productId": 101 
    /// }
    /// </code>
    /// On success, this endpoint returns HTTP 204 with no response body.
    /// </remarks>
    [HttpPost("")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add([FromBody] AddBatchRequest request, CancellationToken cancellationToken)
    {
        var result = await _productBatchService.AddAsync(request, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }
}