using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class ProductBatcheErrors
{
    public static readonly Error NotFound = 
        new("ProductBatch.NotFound", "This product batch doesnt exist", StatusCodes.Status404NotFound);

    
}