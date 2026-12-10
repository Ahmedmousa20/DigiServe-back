using FluentValidation;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using infra.UserContext;
using Services.Error;

namespace services.Modules.Accounts.CharitableOrganizations.Commands.Create;

public sealed class RegisterCharitableOrganizationsValidator : AbstractValidator<RegisterCharitableOrganizationsCommand>
{
    public RegisterCharitableOrganizationsValidator(
        ICharitableOrganizationsRepository charitableOrganizationsRepository,
        IUserContext userContext
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await charitableOrganizationsRepository.AnyAsync(x =>
                        x.CreationUserId == userContext.ProfileId.Value
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
    }
}
