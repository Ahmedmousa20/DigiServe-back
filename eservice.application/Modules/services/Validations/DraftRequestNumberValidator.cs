using core.Extensions;
using core.Models.Services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicantDrafts;
using Services.Error;

public sealed class DraftRequestNumberValidator : AbstractValidator<DraftRequestNumberRequestModel>
{
    public DraftRequestNumberValidator(IApplicantDraftRepository applicantDraftRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.RequestNumber)
            .NotNull()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await applicantDraftRepository.AnyAsync(x => x.RequestNumber == req.RequestNumber, ct);
                }
            )
            .WithMessage(ErrorMessages.REQUEST_NUMBER_NOT_EXIST)
            .When(x => x.RequestNumber.HasValue());
    }
}
