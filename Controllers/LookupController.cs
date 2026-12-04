using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Abstractions;
using PharmacyApi.Contracts.AdjustmentReason;
using PharmacyApi.Contracts.Company;
using PharmacyApi.Contracts.ProductType;
using PharmacyApi.Contracts.UnitOfMeasurement;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupController(ILookupService lookupService) : ControllerBase
{
    private readonly ILookupService _lookupService = lookupService;

    /// <summary>Lists product types and their product counts.</summary>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// [
    ///     { 
    ///         "id": 1, 
    ///         "name": "Tablets", 
    ///         "count": 12 
    ///     }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("all-productTypes")]
    [ProducesResponseType(typeof(IEnumerable<ProductTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProductTypes(CancellationToken cancellationToken = default)
    {
        var result = await _lookupService.GetAllProductTypesAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Creates a product type.</summary>
    /// <remarks>
    /// Example input: 
    /// <code>
    /// { 
    ///     "name": "Tablets" 
    /// }
    /// </code>. 
    /// On success, returns HTTP 200 with no response body.</remarks>
    [HttpPost("productType")]
    [ProducesResponseType(StatusCodes.Status200OK)] [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateProductType([FromBody] ProductTypeRequest request, CancellationToken cancellationToken)
    {
        var result = await _lookupService.CreateProductTypeAsync(request, cancellationToken);

        return result.IsSuccess 
            ? Ok()
            : result.ToProblem();
    }

    /// <summary>Updates a product type.</summary>
    /// <param name="id">The unique product type identifier.</param>
    /// <remarks>
    /// Example input:
    /// <code>
    /// { 
    ///     "name": "Capsules" 
    /// }
    /// </code>. 
    /// On success, returns HTTP 204 with no response body.</remarks>
    [HttpPut("productType/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)] [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateProductType([FromRoute] int id, [FromBody] ProductTypeRequest request, CancellationToken cancellationToken)
    {
        var result = await _lookupService.UpdateProductTypeAsync(id, request, cancellationToken);

        return result.IsSuccess 
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Soft-deactivates a product type.</summary>
    /// <param name="id">The unique product type identifier.</param>
    /// <remarks>
    /// On success, returns HTTP 204 with no response body.
    /// </remarks>
    [HttpDelete("productType/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] [ProducesResponseType(StatusCodes.Status404NotFound)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteProductType([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _lookupService.DeleteProductTypeAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>Lists all companies.</summary>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// [
    ///     { 
    ///         "id": 1, 
    ///         "name": "National Pharma", 
    ///         "phone": "+970599000000", 
    ///         "address": "Ramallah, Palestine" 
    ///     }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("all-companies")]
    [ProducesResponseType(typeof(IEnumerable<CompanyResponse>), StatusCodes.Status200OK)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCompanies(CancellationToken cancellationToken = default)
    {
        var result = await _lookupService.GetAllCompaniesAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Creates a company.</summary>
    /// <remarks>
    /// Example input: 
    /// <code>
    /// { 
    ///     "name": "National Pharma", 
    ///     "phone": "+970599000000", 
    ///     "address": "Ramallah, Palestine" }
    /// </code>. 
    /// On success, returns HTTP 200 with no response body.
    /// </remarks>
    [HttpPost("company")]
    [ProducesResponseType(StatusCodes.Status200OK)] [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateCompany([FromBody] CompanyRequest request, CancellationToken cancellationToken)
    {
        var result = await _lookupService.CreateCompanyAsync(request, cancellationToken);

        return result.IsSuccess 
            ? Ok()
            : result.ToProblem();
    }

    /// <summary>Updates a company.</summary>
    /// <param name="id">The unique company identifier.</param>
    /// <remarks>
    /// Example input: 
    /// <code>
    /// { 
    ///     "name": "National Pharma", 
    ///     "phone": "+970599000000", 
    ///     "address": "Al-Bireh, Palestine" 
    /// }
    /// </code>. 
    /// On success, returns HTTP 204 with no response body.
    /// </remarks>
    [HttpPut("company/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)] [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateCompany([FromRoute] int id, [FromBody] CompanyRequest request, CancellationToken cancellationToken)
    {
        var result = await _lookupService.UpdateCompanyAsync(id, request, cancellationToken);

        return result.IsSuccess 
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Soft-deactivates a company.</summary>
    /// <param name="id">The unique company identifier.</param>
    /// <remarks>
    /// On success, returns HTTP 204 with no response body.
    /// </remarks>
    [HttpDelete("company/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] [ProducesResponseType(StatusCodes.Status404NotFound)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteCompany([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _lookupService.DeleteCompanyAsync(id, cancellationToken);

        return result.IsSuccess 
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Lists all units of measurement.</summary>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// [
    ///     { 
    ///         "id": 1, 
    ///         "name": "Box" 
    ///     }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("units-of-measurement")]
    [ProducesResponseType(typeof(IEnumerable<UnitOfMeasurementResponse>), StatusCodes.Status200OK)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllUnitsOfMeasurement(CancellationToken cancellationToken = default)
    {
        var result = await _lookupService.GetUnitsOfMeasurementAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>Creates a unit of measurement.</summary>
    /// <remarks>
    /// Example input: 
    /// <code>
    /// { 
    ///     "name": "Box" 
    /// }
    /// </code>
    /// On success, returns HTTP 200 with no response body.
    /// </remarks>
    [HttpPost("unit-of-measurement")]
    [ProducesResponseType(StatusCodes.Status200OK)] [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateUnitOfMeasurement([FromBody] UnitOfMeasurementRequest request, CancellationToken cancellationToken)
    {
        var result = await _lookupService.CreateUnitOfMeasurementAsync(request, cancellationToken);

        return result.IsSuccess 
            ? Ok()
            : result.ToProblem();
    }

    /// <summary>Updates a unit of measurement.</summary>
    /// <param name="id">The unique unit of measurement identifier.</param>
    /// <remarks>
    /// Example input: 3
    /// <code>
    /// { 
    ///     "name": "Tablet" 
    /// }
    /// </code>
    /// On success, returns HTTP 204 with no response body.
    /// </remarks>
    [HttpPut("unit-of-measurement/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)] [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateUnitOfMeasurement([FromRoute] int id, [FromBody] UnitOfMeasurementRequest request, CancellationToken cancellationToken)
    {
        var result = await _lookupService.UpdateUnitOfMeasurementAsync(id, request, cancellationToken);

        return result.IsSuccess 
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Soft-deactivates a unit of measurement.</summary>
    /// <param name="id">The unique unit of measurement identifier.</param>
    /// <remarks>
    /// On success, returns HTTP 204 with no response body.
    /// </remarks>
    [HttpDelete("unit-of-measurement/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] [ProducesResponseType(StatusCodes.Status404NotFound)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteUnitOfMeasurement([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _lookupService.DeleteUnitOfMeasurementAsync(id, cancellationToken);

        return result.IsSuccess 
            ? NoContent()
            : result.ToProblem();
    }

    /// <summary>Lists available stock adjustment reasons.</summary>
    /// <remarks>
    /// Example response: 
    /// <code>
    /// [
    ///     { 
    ///         "id": 1, 
    ///         "name": "Expired stock" 
    ///     },
    ///     { 
    ///         "id": 2, 
    ///         "name": "Inventory correction" 
    ///     }
    /// ]
    /// </code>
    /// </remarks>
    [HttpGet("adjustment-reason")]
    [ProducesResponseType(typeof(IEnumerable<AdjustmentReasonResponse>), StatusCodes.Status200OK)] [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAdjustmentReason(CancellationToken cancellationToken = default)
    {
        var result = await _lookupService.GetAllAdjustmentReasonAsync(cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }
}