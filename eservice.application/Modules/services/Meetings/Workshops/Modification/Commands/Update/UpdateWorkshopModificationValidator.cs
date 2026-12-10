using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using integration.Contracts;
using integration.Service;
using Services.Error;
using services.Modules.services.Meetings.Workshops.Modification.Commands.Update;
using static core.Enum.Enum;

public sealed class UpdateWorkshopModificationValidator : AbstractValidator<UpdateWorkshopModificationCommand>
{
    public UpdateWorkshopModificationValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IWorkshopModificationRepository workshopModificationRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await workshopModificationRepository.AnyAsync(x => x.Id == req.Model.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_MODIFICAITION_NOT_EXIST);
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var requestNumber = await workshopModificationRepository.GetRequestNumberByIdAsync(
                        req.Model.Id.Value,
                        ct
                    );
                    var processInstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            requestNumber,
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
        RuleFor(x => x.Model.Id).NotNull().NotEmpty().WithName("Id").WithMessage(ErrorMessages.RequiredInput);

        // ----------------------------------------------------
        // Dates (Gregorian)
        // ----------------------------------------------------
        RuleFor(x => x.Model.MeetingRequestModificationDateModel.IssueDateGregorian)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.MeetingRequestModificationDateModel.DueDateGregorian)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput);

        // ----------------------------------------------------
        // Appointments
        // ----------------------------------------------------
        RuleFor(x => x.Model.MeetingRequestModificationDateModel.IssueAppointment)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.MeetingRequestModificationDateModel.DueAppointment)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput);

        this.RuleForApplicantNotesWhenPendingCompletionOfRequirements(
            x => x.Model.RequestNumber,
            x => x.Model.MeetingRequestApprovalModel?.ApplicantNotesOnRequest,
            applicationInboxRequestRepository
        );
    }
}
