namespace PharmacyApi.Contracts.Product;

public record ProductRequest(
    string Name,
    string ScientificName,
    string Barcode,
    string? Description,
    decimal BuyingPrice,
    decimal SellingPrice,
    bool NeedPrescription,
    int StockQuantity,
    int MinStockLevel,
    int ProductTypeId,
    int CompanyId,
    int UnitOfMeasurementId,

    //TODO: decide wether to add this or not
    // string BatchNumber,
    DateOnly ExpireDate,
    DateOnly? ProductionDate
);