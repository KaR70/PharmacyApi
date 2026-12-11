using PharmacyApi.Enums;

namespace PharmacyApi.Entities;

public class InventoryTransaction
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ReferenceNumber { get; set; }

    public InventoryTransactionType  Type { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int? ProductBatchId { get; set; }
    public ProductBatch? ProductBatch { get; set; }

    public int? AdjustmentReasonId { get; set; }
    public AdjustmentReason AdjustmentReason { get; set; } = null!;

    public int? PaymentId { get; set; }
    public Payment? Payment { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}