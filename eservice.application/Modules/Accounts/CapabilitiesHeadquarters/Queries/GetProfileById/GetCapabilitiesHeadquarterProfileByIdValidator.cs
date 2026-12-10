using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using Services.Error;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetProfileById;

public sealed class GetCapabilitiesHeadquarterProfileByIdValidator
    : AbstractValidator<GetCapabilitiesHeadquarterProfileByIdQuery>
{
    public GetCapabilitiesHeadquarterProfileByIdValidator(
        ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await capabilitiesHeadquarterRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.HEADQUARTER_NOT_FOUND);
    }
}
