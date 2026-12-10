using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using integration.Contracts;
using integration.Service;
using Services.Error;
using services.Modules.services.VisaAttestation.Command.Update;
using static core.Enum.Enum;

namespace services.Modules.services.VisaAttestation.Commend.Update;

public sealed class UpdateVisaAttestationValidator : AbstractValidator<UpdateVisaAttestationCommand>
{
    public UpdateVisaAttestationValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        //RuleFor(x => x.Model.VisaAttestationGeneralDataModel)
        //    .NotNull()
        //    .WithMessage(ErrorMessages.VisaAttestationREASON_ISREQUERED);

        //RuleFor(x => x.Model.VisaAttestationGeneralDataModel)
        //    .SetValidator(x => new RequestVisaAttestationReasonValidator());

        //RuleFor(x => new RequestNumberRequestModel(x.Model.VisaAttestationGeneralDataModel.RequestNumber))
        //    .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));

        //RuleFor(x => new RequestNumberRequestModel(x.Model.VisaAttestationGeneralDataModel.ParentRequestNumber))
        //    .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
        //    .When(x => x.Model.VisaAttestationGeneralDataModel.ParentRequestNumber.HasValue());

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var processInstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            req.Model.VisaAttestationModel.RequestNumber,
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
