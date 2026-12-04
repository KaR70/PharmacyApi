using PharmacyApi.Abstractions;

namespace PharmacyApi.Errors;

public static class CompanyErrors
{
    public static readonly Error DuplicatedCompany = 
        new ("Company.DuplicatedCompany", "Another Company with the same name already exists", StatusCodes.Status409Conflict);
    public static readonly Error NotFound = 
        new("Company.NotFound", "This Company doesnt exist", StatusCodes.Status404NotFound);
}