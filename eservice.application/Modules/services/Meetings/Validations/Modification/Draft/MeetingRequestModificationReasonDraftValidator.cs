using core.Extensions;
using core.Models.Services.Meetings.Modification.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.Modification.Draft;

public class MeetingRequestModificationReasonDraftValidator : AbstractValidator<MeetingRequestModificationReasonModel>
{
    public MeetingRequestModificationReasonDraftValidator()
    {
        RuleFor(x => x.EditReason)
            .MaximumLength(2000)
            .WithMessage(ErrorMessages.DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS)
            .When(x => x.EditReason.HasValue());
    }
}
