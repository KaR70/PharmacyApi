using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class ProductErrors
{
    public static readonly Error DuplicatedProduct = 
        new("Product.DuplicatedProduct", "Another Product with the same name already exists", StatusCodes.Status409Conflict);
    public static readonly Error DuplicatedBarcode = 
        new("Product.DuplicatedBarcode", "Another Product with the same barcode already exists", StatusCodes.Status409Conflict);
    public static readonly Error NotFound = 
        new("Product.NotFound", "This Product doesnt exist", StatusCodes.Status404NotFound);
}