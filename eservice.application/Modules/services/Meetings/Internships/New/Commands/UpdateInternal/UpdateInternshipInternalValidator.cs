using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;
using Services.Error;

namespace services.Modules.services.Meetings.Internships.New.Commands.UpdateInternal;

internal class UpdateInternshipInternalValidator : AbstractValidator<UpdateInternshipInternalCommend>
{
    public UpdateInternshipInternalValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.NameModel.NameEn)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_NAME_EN_REQUIRED)
            .MaximumLength(200)
            .WithMessage(ErrorMessages.MEETING_NAME_EN_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.Model.NameModel.NameAr)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_NAME_AR_REQUIRED)
            .MaximumLength(200)
            .WithMessage(ErrorMessages.MEETING_NAME_AR_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.Model.NameModel.ShortName)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_SHORT_NAME_REQUIRED)
            .When(x => x.HasValue())
            .MaximumLength(50)
            .WithMessage(ErrorMessages.MEETING_SHORT_NAME_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.Model.DateModel.IssueAppointment)
            .LessThan(x => x.Model.DateModel.DueAppointment)
            .WithMessage(ErrorMessages.MEETING_ISSUE_BEFORE_DUE)
            .When(x => x.HasValue());

        RuleFor(x => x.Model.DateModel.IssueDateGregorian)
            .NotEmpty()
            .WithMessage(ErrorMessages.ISSUE_DATE_GREGORIAN)
            .When(x => x.HasValue());

        RuleFor(x => x.Model.DateModel.DueDateGregorian)
            .NotEmpty()
            .WithMessage(ErrorMessages.DUE_DATE_GREGORIAN_IS_REQUIRED)
            .GreaterThan(x => x.Model.DateModel.IssueDateGregorian)
            .WithMessage(ErrorMessages.DUE_DATE_GREGORIAN_MUST_BE_GREATER_THAN_ISSUE_DATE_GREGORIAN)
            .When(x => x.HasValue());

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
