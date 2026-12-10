using FluentValidation;

namespace services.Modules.Accounts.TrainingCenters.Commands.Register;

public sealed class RegisterTrainingCenterValidator : AbstractValidator<RegisterTrainingCenterCommand>
{
    public RegisterTrainingCenterValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
    }
}
