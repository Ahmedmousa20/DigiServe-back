using core.Extensions;
using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New.Draft;

public sealed class MeetingRequestCategoryAndAddressDraftModelValidator
    : AbstractValidator<MeetingRequestCategoryAndAddressModel>
{
    public MeetingRequestCategoryAndAddressDraftModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage(ErrorMessages.DESCRIPTION_CANNOT_EXCEED_2000_CHARACTERS)
            .When(x => x.HasValue());

        RuleFor(x => x.ActiveParticipantName)
            .MaximumLength(250)
            .When(x => x.ActiveParticipantName.HasValue())
            .WithMessage(ErrorMessages.ACTIVE_PARTICIPANT_NAME_CANNOT_VIOLATE_250_LENGTH);
    }
}
