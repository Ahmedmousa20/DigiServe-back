using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.UserContext;
using Services.Error;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetByRequestNumber;

public sealed class GetGatheringByRequestNumberValidator : AbstractValidator<GetWorkshopByRequestNumberQuery>
{
    public GetGatheringByRequestNumberValidator(IWorkshopRepository workshopRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await workshopRepository.AnyAsync(x => x.RequestNumber == req.RequestNumber, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_NOT_EXIST);
    }
}
