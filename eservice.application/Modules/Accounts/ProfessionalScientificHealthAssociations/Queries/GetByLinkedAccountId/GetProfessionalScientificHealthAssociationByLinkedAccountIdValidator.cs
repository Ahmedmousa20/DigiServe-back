using FluentValidation;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using Services.Error;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByLinkedAccountId;

public sealed class GetProfessionalScientificHealthAssociationByLinkedAccountIdValidator
    : AbstractValidator<GetProfessionalScientificHealthAssociationByLinkedAccountIdQuery>
{
    public GetProfessionalScientificHealthAssociationByLinkedAccountIdValidator(
        IProfessionalScientificHealthAssociationRepository ProfessionalScientificHealthAssociationRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await ProfessionalScientificHealthAssociationRepository.AnyAsync(
                        x => x.FkLinkedAccountId == req.LinkedAccountId,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.HEADQUARTER_NOT_FOUND);
    }
}
