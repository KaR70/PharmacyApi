namespace PharmacyApi.Contracts.Company;

public record CompanyResponse(
    int Id,
    string Name,
    string? Phone,
    string? Address
);