using FluentValidation;

namespace PharmacyApi.Contracts.Inventory;

public class AdjustStockRequestValidator : AbstractValidator<AdjustStockRequest>
{
    public AdjustStockRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0);

        RuleFor(x => x.ProductBatchId)
            .GreaterThan(0);

        RuleFor(x => x.ReasonId)
            .GreaterThan(0);

        RuleFor(x => x.AmountToBeAdjusted)
            .GreaterThan(0);

        RuleFor(x => x.AdjustmentType)
            .IsInEnum()
            .WithMessage("Invalid transaction type specified.");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters.");
    }
}