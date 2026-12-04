namespace PharmacyApi.Contracts.ProductBatch;

public record AddBatchRequest(
    int Quantity,
    DateOnly ExpireDate,
    DateOnly? ProductionDate,
    int ProductId
);