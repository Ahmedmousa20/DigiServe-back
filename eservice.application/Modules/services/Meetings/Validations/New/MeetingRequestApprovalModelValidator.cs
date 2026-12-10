using core.Models.services.Meetings.New.WriteModels;
using FluentValidation;
using Services.Error;

namespace services.Modules.services.Meetings.Validations.New;

public sealed class MeetingRequestApprovalModelValidator : AbstractValidator<MeetingRequestApprovalModel>
{
    public MeetingRequestApprovalModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x).Must(x => x.IsValid()).WithMessage(ErrorMessages.MUST_APPROVE_FOR_ALL_CODITIONS);
    }
}
