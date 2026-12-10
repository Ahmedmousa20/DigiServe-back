using FluentValidation;
using infra.Repository.Modules.Accounts.Governmentals;
using infra.UserContext;
using Services.Error;

namespace services.Modules.Accounts.Governmentals.Commands.Register;

public sealed class RegisterGovernmentalValidator : AbstractValidator<RegisterGovernmentalCommand>
{
    public RegisterGovernmentalValidator(IGovernmentalRepository governmentalRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await governmentalRepository.AnyAsync(x => x.CreationUserId == userContext.ProfileId.Value);
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
    }
}
