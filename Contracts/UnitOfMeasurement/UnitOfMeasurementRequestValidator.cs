using FluentValidation;

namespace PharmacyApi.Contracts.UnitOfMeasurement;

public class UnitOfMeasurementRequestValidator : AbstractValidator<UnitOfMeasurementRequest>
{
    public UnitOfMeasurementRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(50);
    }
}