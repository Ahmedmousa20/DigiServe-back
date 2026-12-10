using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using integration.Service;
using Services.Error;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.Update.UpdateGatheringModificationRequest;

public sealed class UpdateGatheringModificationRequestValidator
    : AbstractValidator<UpdateGatheringModificationRequestCommand>
{
    public UpdateGatheringModificationRequestValidator(
        IGatheringModificationRepository gatheringModificationRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        // ----------------------------------------------------
        // Entity Exists
        // ----------------------------------------------------
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await gatheringModificationRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.GATHERING_MODIFICAITION_NOT_EXIST);

        // ----------------------------------------------------
        // Workflow check (same logic)
        // ----------------------------------------------------
        //RuleFor(x => x)
        //    .MustAsync(
        //        async (req, ct) =>
        //        {
        //            var requestNumber = await gatheringModificationRepository.GetRequestNumberByIdAsync(req.Id, ct);

        //            var processInstanceId =
        //                await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
        //                    requestNumber,
        //                    ct
        //                );

        //            return await workflowService.GuranteeMessageExistAsync(
        //                new FireFlowableMessageContract
        //                {
        //                    MessageType = FlowableMessage.CitizenUpdated,
        //                    ProcessInstanceId = processInstanceId,
        //                },
        //                ct
        //            );
        //        }
        //    )
        //    .WithMessage(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        // ----------------------------------------------------
        // ID
        // ----------------------------------------------------
        //RuleFor(x => x.Id)
        //    .NotEmpty()
        //    .WithName("Id")
        //    .WithMessage(ErrorMessages.RequiredInput);

        //// ----------------------------------------------------
        //// Dates (Gregorian)
        //// ----------------------------------------------------
        //RuleFor(x => x.Request.IssueDateGregorian)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.RequiredInput);

        //RuleFor(x => x.Request.DueDateGregorian)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .GreaterThan(x => x.Request.IssueDateGregorian)
        //    .WithMessage(ErrorMessages.MUST_BE_GREATER_THAN);

        //// ----------------------------------------------------
        //// Appointments
        //// ----------------------------------------------------
        //RuleFor(x => x.Request.IssueAppointment)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.RequiredInput);

        //RuleFor(x => x.Request.DueAppointment)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .NotEmpty()
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .GreaterThan(x => x.Request.IssueAppointment)
        //    .WithMessage(ErrorMessages.MUST_BE_GREATER_THAN);
    }
}
