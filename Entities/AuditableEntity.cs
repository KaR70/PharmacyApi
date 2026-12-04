using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyApi.Entities;

public class AuditableEntity
{
    [ForeignKey("CreatedBy")]
    public string CreatedById { get; set; } = string.Empty;
    [ForeignKey("UpdatedBy")]
    public string? UpdatedById { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedOn { get; set; }

    public ApplicationUser CreatedBy { get; set; } = default!;
    public ApplicationUser? UpdatedBy { get; set; }
}