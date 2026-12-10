using FluentValidation;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using Services.Error;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.GetByLinkedAccountId;

public sealed class GetCharitableOrganizationsByLinkedAccountIdValidator
    : AbstractValidator<GetCharitableOrganizationsByLinkedAccountIdQuery>
{
    public GetCharitableOrganizationsByLinkedAccountIdValidator(
        ICharitableOrganizationsRepository charitableOrganizationsRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await charitableOrganizationsRepository.AnyAsync(
                        x => x.FkLinkedAccountId == req.LinkedAccountId,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.HEADQUARTER_NOT_FOUND);
    }
}
