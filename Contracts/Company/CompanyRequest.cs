namespace PharmacyApi.Contracts.Company;

public record CompanyRequest(
    string Name,
    string? Phone,
    string? Address
);