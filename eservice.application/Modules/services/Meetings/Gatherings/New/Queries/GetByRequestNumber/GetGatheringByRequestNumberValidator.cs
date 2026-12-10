using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.UserContext;
using Services.Error;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetByRequestNumber;

public sealed class GetGatheringByRequestNumberValidator : AbstractValidator<GetGatheringByRequestNumberQuery>
{
    public GetGatheringByRequestNumberValidator(IGatheringRepository gatheringRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await gatheringRepository.AnyAsync(x => x.RequestNumber == req.RequestNumber, ct);
                }
            )
            .WithMessage(ErrorMessages.GATHERING_NOT_EXIST);
    }
}
