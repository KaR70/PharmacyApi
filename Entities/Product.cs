namespace PharmacyApi.Entities;

// TODO: Do tthis when adding the user and claim logic
public class Product //: AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BuyingPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinStockLevel { get; set; }
    public bool NeedPrescription { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int UnitOfMeasurementId { get; set; }
    public UnitOfMeasurement UnitOfMeasurement { get; set; } = null!;

    public int ProductTypeId { get; set; }
    public ProductType ProductType { get; set; } = null!;


    public ICollection<ProductBatch> Batches { get; set; } = [];
    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = [];
}