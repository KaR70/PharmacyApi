namespace PharmacyApi.Entities;

public class AdjustmentReason
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = [];
}