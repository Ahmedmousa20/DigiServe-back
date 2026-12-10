using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Services.Error;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetById;

public sealed class GetGatheringByIdValidator : AbstractValidator<GetGatheringByIdQuery>
{
    public GetGatheringByIdValidator(IGatheringRepository gatheringRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await gatheringRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.GATHERING_NOT_EXIST);
    }
}
