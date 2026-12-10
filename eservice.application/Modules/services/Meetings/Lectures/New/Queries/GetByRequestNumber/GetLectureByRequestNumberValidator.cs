using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.UserContext;
using Services.Error;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetByRequestNumber;

public sealed class GetGatheringByRequestNumberValidator : AbstractValidator<GetLectureByRequestNumberQuery>
{
    public GetGatheringByRequestNumberValidator(ILectureRepository LectureRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await LectureRepository.AnyAsync(x => x.RequestNumber == req.RequestNumber, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_NOT_EXIST);
    }
}
