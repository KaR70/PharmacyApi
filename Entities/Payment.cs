namespace PharmacyApi.Entities;

public class Payment
{
    public int Id { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingPayment => TotalPrice - PaidAmount;
    public DateOnly PurchaseDate { get; set; }
    public DateOnly DueDate { get; set; }
    public string? Supplier { get; set; }

    public ICollection<InventoryTransaction> Transactions { get; set; } =  [];
}