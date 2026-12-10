using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using Services.Error;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetById;

public sealed class GetLectureByIdValidator : AbstractValidator<GetLectureByIdQuery>
{
    public GetLectureByIdValidator(ILectureRepository LectureRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await LectureRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_NOT_EXIST);
    }
}
