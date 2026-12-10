using FluentValidation;

namespace services.Modules.Payments.ServicePrices.Commands.Create;

public sealed class CreateServicePriceValidator : AbstractValidator<CreateServicePriceCommand>
{
    public CreateServicePriceValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        //
    }
}
