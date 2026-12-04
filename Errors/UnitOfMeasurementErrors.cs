using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class UnitOfMeasurementErrors
{
    public static readonly Error DuplicatedUnitOfMeasurement = 
        new ("UnitOfMeasurement.DuplicatedUnitOfMeasurement", "Unit Of Measurement already exists", StatusCodes.Status409Conflict);    
    public static readonly Error NotFound = 
        new("UnitOfMeasurement.NotFound", "This unit of measurement doesnt exist", StatusCodes.Status404NotFound);
}