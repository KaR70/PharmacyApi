using System.Data;
using FluentValidation;

namespace PharmacyApi.Contracts.Inventory;

public class SellRequestValidator : AbstractValidator<SellRequest>
{
    public SellRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0);
    }
}