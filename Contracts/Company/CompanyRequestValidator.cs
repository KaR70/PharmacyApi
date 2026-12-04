using FluentValidation;

namespace PharmacyApi.Contracts.Company;

public class CompanyRequestValidator : AbstractValidator<CompanyRequest>
{
    public CompanyRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(140);

        RuleFor(x => x.Phone)
            .MaximumLength(13);

        RuleFor(x => x.Address)
            .MaximumLength(500);
    }
}