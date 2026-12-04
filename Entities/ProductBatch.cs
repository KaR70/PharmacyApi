namespace PharmacyApi.Entities;

public class ProductBatch
{
    public int Id { get; set; }
    
    //TODO: decide wether to add this or not
    // public string BatchNumber { get; set; } = string.Empty;
    public int Quantity { get; set; } 
    public DateOnly ExpireDate { get; set; }
    public DateOnly? ProductionDate { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = [];
}