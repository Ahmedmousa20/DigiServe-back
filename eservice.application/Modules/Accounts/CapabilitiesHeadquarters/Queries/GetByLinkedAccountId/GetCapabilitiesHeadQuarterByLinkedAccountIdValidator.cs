using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using Services.Error;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByLinkedAccountId;

public sealed class GetCapabilitiesHeadquarterByLinkedAccountIdValidator
    : AbstractValidator<GetCapabilitiesHeadquarterByLinkedAccountIdQuery>
{
    public GetCapabilitiesHeadquarterByLinkedAccountIdValidator(
        ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await capabilitiesHeadquarterRepository.AnyAsync(
                        x => x.FkLinkedAccountId == req.LinkedAccountId,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.HEADQUARTER_NOT_FOUND);
    }
}
