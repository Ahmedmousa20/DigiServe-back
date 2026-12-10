using core.Models.SharedModels.Requests;
using FluentValidation;

namespace services.Validation.Shared;

public class CharedModelValidator : AbstractValidator<SharedModel>
{
    public CharedModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
    }
}
