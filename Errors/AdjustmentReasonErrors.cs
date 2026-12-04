using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class AdjustmentReasonErrors
{
    public static readonly Error NotFound = 
        new("AdjustmentReason.NotFound", "This adjustment reason batch doesnt exist", StatusCodes.Status404NotFound);
}