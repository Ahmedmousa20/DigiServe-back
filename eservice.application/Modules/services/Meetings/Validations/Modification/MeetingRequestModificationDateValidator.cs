using core.Models.Services.Meetings.Modification.WriteModels;
using FluentValidation;

namespace services.Modules.services.Meetings.Validations.Modification;

public class MeetingRequestModificationDateValidator : AbstractValidator<MeetingRequestModificationDateModel>
{
    public MeetingRequestModificationDateValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        //RuleFor(x => x.IssueAppointment)
        //    .LessThan(x => x.DueAppointment)
        //    .WithMessage(ErrorMessages.MEETING_ISSUE_BEFORE_DUE);

        //RuleFor(x => x.IssueDateGregorian)
        //    .LessThanOrEqualTo(x => x.DueDateGregorian)
        //    .WithMessage(ErrorMessages.MEETING_ISSUE_BEFORE_DUE);
    }
}
