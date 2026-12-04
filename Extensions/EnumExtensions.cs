using PharmacyApi.Enums;

namespace PharmacyApi.Extensions;

public static class EnumExtensions
{
    public static string ToArabicString(this InventoryTransactionType type, int? adjustmentReasonId)
    {
        if (adjustmentReasonId.HasValue)
            return "تسوية";

        return type switch
        {
            InventoryTransactionType.Sell => "صادر",
            InventoryTransactionType.Purchase => "وارد",
            _ => "أخرى"
        };
    }
}