using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;
using integration.Contracts;
using integration.Service;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.AttachCivilDefenseDocument;

public sealed class AttachAccompanyingConsumptiveCivilDefenseDocumentValidator
    : AbstractValidator<AttachAccompanyingConsumptiveCivilDefenseDocumentCommand>
{
    public AttachAccompanyingConsumptiveCivilDefenseDocumentValidator(
        IAccompanyingConsumptiveRepository accompanyingConsumptiveRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (request, cancellationToken) =>
                {
                    return await accompanyingConsumptiveRepository.AnyAsync(
                        x => x.RequestNumber == request.Model.RequestNumber,
                        cancellationToken
                    );
                }
            )
            .WithMessage(ErrorMessages.REQUEST_NUMBER_NOT_EXIST);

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
                            MessageType = FlowableMessage.CivilDefenseAttached,
                            ProcessInstanceId = processInstanceId,
                        },
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);
    }
}
