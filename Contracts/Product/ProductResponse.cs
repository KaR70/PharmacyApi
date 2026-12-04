namespace PharmacyApi.Contracts.Product;

public record ProductResponse(
    int Id,
    int BatchId,
    string Name,
    string ScientificName,
    string Barcode,
    string Company,
    string ProductType,
    // TODO: make it that a product can have more than one unitofmeasurement(ex: by Box/Tablet)
    string UnitOfMeasurement,
    string? Description,
    decimal BuyingPrice,
    decimal SellingPrice,
    int StockQuantity,
    int MinStockLevel,
    bool NeedPrescription,

    // TODO: Remove this from here andd add it to the batch response or map it to the expire date in the batch
    DateOnly ExpireDate
);