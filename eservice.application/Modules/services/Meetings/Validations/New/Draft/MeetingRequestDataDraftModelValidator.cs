using core.Extensions;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New.Draft;

public sealed class MeetingRequestDataDraftModelValidator : AbstractValidator<MeetingRequestDataModel>
{
    public MeetingRequestDataDraftModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.NameEn)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.MEETING_NAME_EN_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.NameAr)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.MEETING_NAME_AR_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.ShortName)
            .MaximumLength(250)
            .WithMessage(ErrorMessages.MEETING_SHORT_NAME_TOO_LONG)
            .When(x => x.HasValue());
    }
}
