namespace PharmacyApi.Contracts.Inventory;

public record SellRequest(
    string Barcode,
    int Quantity
);