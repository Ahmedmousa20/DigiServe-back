using core.Extensions;
using core.Models.services;
using core.Models.Services.Meetings.Lectures.New.WriteModels.Internal;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Lectures.New.Commands.UpdateInternal;

internal class UpdateLectureInternalValidator : AbstractValidator<UpdateInternalLectureModel>
{
    public UpdateLectureInternalValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.nameModel.NameEn)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_NAME_EN_REQUIRED)
            .MaximumLength(200)
            .WithMessage(ErrorMessages.MEETING_NAME_EN_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.nameModel.NameAr)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_NAME_AR_REQUIRED)
            .MaximumLength(200)
            .WithMessage(ErrorMessages.MEETING_NAME_AR_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.nameModel.ShortName)
            .NotEmpty()
            .WithMessage(ErrorMessages.MEETING_SHORT_NAME_REQUIRED)
            .When(x => x.HasValue())
            .MaximumLength(50)
            .WithMessage(ErrorMessages.MEETING_SHORT_NAME_TOO_LONG)
            .When(x => x.HasValue());

        RuleFor(x => x.dateModel.IssueAppointment)
            .LessThan(x => x.dateModel.DueAppointment)
            .WithMessage(ErrorMessages.MEETING_ISSUE_BEFORE_DUE)
            .When(x => x.HasValue());
        // Required dates
        RuleFor(x => x.dateModel.IssueDateGregorian)
            .NotEmpty()
            .WithMessage(ErrorMessages.ISSUE_DATE_GREGORIAN)
            .When(x => x.HasValue());

        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.RequestNumber.HasValue());
    }
}
