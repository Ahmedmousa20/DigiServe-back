using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using Services.Error;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetById;

public sealed class GetWorkshopByIdValidator : AbstractValidator<GetWorkshopByIdQuery>
{
    public GetWorkshopByIdValidator(IWorkshopRepository workshopRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await workshopRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_NOT_EXIST);
    }
}
