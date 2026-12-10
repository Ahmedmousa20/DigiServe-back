using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using integration.Contracts;
using integration.Service;
using Services.Error;
using services.Modules.services.Meetings.Lectures.Modification.Commands.Update;
using static core.Enum.Enum;

public sealed class UpdateLectureModificationValidator : AbstractValidator<UpdateLectureModificationCommand>
{
    public UpdateLectureModificationValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        ILectureModificationRepository LectureModificationRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await LectureModificationRepository.AnyAsync(x => x.Id == req.Model.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.WORKSHOP_MODIFICAITION_NOT_EXIST);
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var requestNumber = await LectureModificationRepository.GetRequestNumberByIdAsync(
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
        //// ----------------------------------------------------
        //RuleFor(x => x.Model.MeetingRequestModificationDateModel.IssueDateGregorian)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.RequiredInput);

        //RuleFor(x => x.Model.MeetingRequestModificationDateModel.DueDateGregorian)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .GreaterThan(x => x.Model.MeetingRequestModificationDateModel.IssueDateGregorian)
        //    .WithMessage(ErrorMessages.MUST_BE_GREATER_THAN);

        // ----------------------------------------------------
        // Appointments
        // ----------------------------------------------------
        RuleFor(x => x.Model.MeetingRequestModificationDateModel.IssueAppointment)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingRequestModificationDateModel.IssueAppointment.HasValue);

        RuleFor(x => x.Model.MeetingRequestModificationDateModel.DueAppointment)
            .NotNull()
            .WithMessage(ErrorMessages.RequiredInput)
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.MeetingRequestModificationDateModel.IssueAppointment.HasValue);
    }
}
