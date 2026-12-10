using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using integration.Contracts;
using integration.Service;
using Services.Error;
using services.Modules.services.Meetings.Gatherings.Modification.Commands.Update;
using static core.Enum.Enum;

public sealed class UpdateGatheringModificationValidator : AbstractValidator<UpdateGatheringModificationCommand>
{
    public UpdateGatheringModificationValidator(
        IGatheringModificationRepository gatheringModificationRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await gatheringModificationRepository.AnyAsync(
                        x => x.RequestNumber == req.Model.RequestNumber,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.INTERNSHIP_MODIFICAITION_NOT_EXIST);

        //THIS VALIDATION IS NOT IN ANY OTHER SERVICE AND IT IS THE REASON WHY THE MODIFICATION UPDATE NOT WORKING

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
