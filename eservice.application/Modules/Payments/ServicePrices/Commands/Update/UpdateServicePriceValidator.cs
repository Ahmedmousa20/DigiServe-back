using FluentValidation;

namespace services.Modules.Payments.ServicePrices.Commands.Update;

public sealed class UpdateServicePriceValidator : AbstractValidator<UpdateServicePriceCommand>
{
    public UpdateServicePriceValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        //
    }
}
