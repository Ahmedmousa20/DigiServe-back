using System.Net;
using eservice_api.Controllers.Shared;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.AttachCivilDefenseDocument;

internal sealed class AttachAccompanyingConsumptiveCivilDefenseDocumentHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IAccompanyingConsumptiveRepository accompanyingConsumptiveRepository,
    IWorkflowService workflowService
) : IRequestHandler<AttachAccompanyingConsumptiveCivilDefenseDocumentCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(
        AttachAccompanyingConsumptiveCivilDefenseDocumentCommand request,
        CancellationToken cancellationToken
    )
    {
        var accompanyingConsumptive = await accompanyingConsumptiveRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        accompanyingConsumptive.CivilDefenseDocId = request.Model.CivilDefenseDocId;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region workflow
        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                MessageType = FlowableMessage.CivilDefenseAttached,
                ProcessInstanceId = inbox.ProcessInstanceId,
            },
            cancellationToken
        );
        #endregion

        return new((int)HttpStatusCode.OK);
    }
}
