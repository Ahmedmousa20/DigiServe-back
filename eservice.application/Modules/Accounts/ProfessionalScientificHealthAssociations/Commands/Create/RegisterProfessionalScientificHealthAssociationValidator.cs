using FluentValidation;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using infra.UserContext;
using Services.Error;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Commands.Create;

public sealed class RegisterProfessionalScientificHealthAssociationValidator
    : AbstractValidator<RegisterProfessionalScientificHealthAssociationCommand>
{
    public RegisterProfessionalScientificHealthAssociationValidator(
        IProfessionalScientificHealthAssociationRepository ProfessionalScientificHealthAssociationRepository,
        IUserContext userContext
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return !await ProfessionalScientificHealthAssociationRepository.AnyAsync(x =>
                        x.CreationUserId == userContext.ProfileId.Value
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
    }
}
