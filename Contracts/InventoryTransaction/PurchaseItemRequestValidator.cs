using FluentValidation;

namespace PharmacyApi.Contracts.InventoryTransaction;

public class PurchaseItemRequestValidator : AbstractValidator<PurchaseItemRequest>
{
    public PurchaseItemRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Count)
            .GreaterThan(0);

        RuleFor(x => x.BuyingPrice)
            .GreaterThan(0);

        RuleFor(x => x.SellingPrice)
            .GreaterThan(x => x.BuyingPrice);

        RuleFor(x => x.ExpireDate)
            .Must(expireDate => expireDate > DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("Expiry date must be in the future.");
    }
}