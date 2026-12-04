using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class ProductTypeErrors
{
    public static readonly Error DuplicatedProductType = 
        new("ProductType.DuplicatedProductType", "Another Product Type with the same name already exists", StatusCodes.Status409Conflict);
    public static readonly Error NotFound = 
        new("ProductType.NotFound", "This Product Type doesnt exist", StatusCodes.Status404NotFound);
    public static readonly Error HasActiveProducts = 
        new("ProductType.HasActiveProducts", "Cannot delete this product type because it still has active products assigned to it.", StatusCodes.Status409Conflict);
}