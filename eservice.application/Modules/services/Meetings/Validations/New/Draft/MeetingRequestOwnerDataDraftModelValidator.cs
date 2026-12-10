using core.Extensions;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New.Draft;

public sealed class MeetingRequestOwnerDataDraftModelValidator : AbstractValidator<MeetingRequestOwnerDataModel>
{
    public MeetingRequestOwnerDataDraftModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.UnifiedNumber)
            .MaximumLength(50)
            .WithMessage(ErrorMessages.UNIFIED_NUMBER_CANNOT_EXCEED_50_CHARACTERS)
            .When(x => x.HasValue());

        RuleFor(x => x.AttachmentUrl)
            .MaximumLength(400)
            .When(x => x.AttachmentUrl.HasValue())
            .WithMessage(ErrorMessages.ATTACHMENT_URL_CANNOT_EXCEED_400_CHARACTERS);
    }
}
