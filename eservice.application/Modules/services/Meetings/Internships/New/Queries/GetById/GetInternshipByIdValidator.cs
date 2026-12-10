using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using services.Modules.services.Meetings.Workshops.New.Queries.GetById;
using Services.Error;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetById;

public sealed class GetInternshipByIdValidator : AbstractValidator<GetWorkshopByIdQuery>
{
    public GetInternshipByIdValidator(IInternshipRepository internshipRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await internshipRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_NOT_EXIST);
    }
}
