using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using integration.Contracts;
using integration.Service;
using services.Modules.services.Cancellation.Validations;
using services.Modules.services.Validations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Commend.Update;

public sealed class UpdateCancellationValidator : AbstractValidator<UpdateCancellationCommand>
{
    public UpdateCancellationValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model.CancellationGeneralDataModel)
            .NotNull()
            .WithMessage(ErrorMessages.CANCELLATIONREASON_ISREQUERED);

        RuleFor(x => x.Model.CancellationGeneralDataModel).SetValidator(x => new RequestCancellationReasonValidator());

        RuleFor(x => new RequestNumberRequestModel(x.Model.CancellationGeneralDataModel.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));

        RuleFor(x => new RequestNumberRequestModel(x.Model.CancellationGeneralDataModel.ParentRequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.CancellationGeneralDataModel.ParentRequestNumber.HasValue());

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var processInstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            req.Model.CancellationGeneralDataModel.RequestNumber,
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
    }
}
