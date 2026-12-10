using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.UserContext;
using Services.Error;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Create;

public sealed class RegisterCapabilitiesHeadquarterValidator : AbstractValidator<RegisterCapabilitiesHeadquarterCommand>
{
    public RegisterCapabilitiesHeadquarterValidator(
        ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
        IUserContext userContext
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await capabilitiesHeadquarterRepository.AnyAsync(x =>
                        x.CreationUserId == userContext.ProfileId.Value
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
    }
}
