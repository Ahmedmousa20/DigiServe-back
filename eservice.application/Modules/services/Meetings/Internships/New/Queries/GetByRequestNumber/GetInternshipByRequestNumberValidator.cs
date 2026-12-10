using FluentValidation;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using infra.UserContext;
using Services.Error;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetByRequestNumber;

public sealed class GetInternshipByRequestNumberValidator : AbstractValidator<GetInternshipByRequestNumberQuery>
{
    public GetInternshipByRequestNumberValidator(IInternshipRepository internshipRepository, IUserContext userContext)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await internshipRepository.AnyAsync(x => x.RequestNumber == req.RequestNumber, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_NOT_EXIST);
    }
}
