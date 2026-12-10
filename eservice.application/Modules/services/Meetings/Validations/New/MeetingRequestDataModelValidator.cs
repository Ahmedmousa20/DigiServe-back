using core.Extensions;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New;

public sealed class MeetingRequestDataModelValidator : AbstractValidator<MeetingRequestDataModel>
{
    public MeetingRequestDataModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.NameEn)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_NAME_EN_REQUIRED)
            .MaximumLength(200)
            .WithMessage(ErrorMessages.MEETING_NAME_EN_TOO_LONG);

        RuleFor(x => x.NameAr)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_NAME_AR_REQUIRED)
            .MaximumLength(200)
            .WithMessage(ErrorMessages.MEETING_NAME_AR_TOO_LONG);

        RuleFor(x => x.ShortName)
            .MaximumLength(50)
            .WithMessage(ErrorMessages.MEETING_SHORT_NAME_TOO_LONG)
            .When(x => x.HasValue());
    }
}
