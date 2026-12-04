using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class InventoryErrors
{
    public static readonly Error InsufficientStock = new(
        "Inventory.InsufficientStock",
        "The requested deduction amount exceeds the available stock quantity.",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error NotFound = new(
        "Transaction.NotFound", 
        "This Transaction doesnt exist", 
        StatusCodes.Status404NotFound
    );
}