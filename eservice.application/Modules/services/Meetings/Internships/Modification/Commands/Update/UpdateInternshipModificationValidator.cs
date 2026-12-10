using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using integration.Contracts;
using integration.Service;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.Update;

public sealed class UpdateInternshipModificationValidator : AbstractValidator<UpdateInternshipModificationCommand>
{
    public UpdateInternshipModificationValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IInternshipModificationRepository internshipModificationRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await internshipModificationRepository.AnyAsync(
                        x => x.RequestNumber == req.Model.RequestNumber,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.INTERNSHIP_MODIFICAITION_NOT_EXIST);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var processInstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            req.Model.RequestNumber,
                            ct
                        );
                    return await workflowService.GuranteeMessageExistAsync(
                        new FireFlowableMessageContract()
                        {
                            MessageType = FlowableMessage.CitizenUpdated,
                            ProcessInstanceId = processInstanceId,
                        },
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        // ----------------------------------------------------
        // ID
        // ----------------------------------------------------
        //RuleFor(x => x.Model.MeetingRequestModificationGeneralDataModel.Id)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("Id")
        //    .WithMessage(ErrorMessages.RequiredInput);

        // ----------------------------------------------------
        // Dates (Gregorian)
        // ----------------------------------------------------
        RuleFor(x => x.Model.MeetingRequestModificationDateModel.IssueDateGregorian)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged);

        RuleFor(x => x.Model.MeetingRequestModificationDateModel.DueDateGregorian)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged);

        // ----------------------------------------------------
        // Appointments
        // ----------------------------------------------------
        RuleFor(x => x.Model.MeetingRequestModificationDateModel.IssueAppointment)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged);

        RuleFor(x => x.Model.MeetingRequestModificationDateModel.DueAppointment)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged);
    }
}
