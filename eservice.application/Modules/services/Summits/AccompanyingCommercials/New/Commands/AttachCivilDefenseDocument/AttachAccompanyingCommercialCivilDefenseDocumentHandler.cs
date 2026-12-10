using System.Net;
using eservice_api.Controllers.Shared;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.AttachCivilDefenseDocument;

internal sealed class AttachAccompanyingCommercialCivilDefenseDocumentHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IAccompanyingCommercialRepository accompanyingCommercialRepository,
    IWorkflowService workflowService
) : IRequestHandler<AttachAccompanyingCommercialCivilDefenseDocumentCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(
        AttachAccompanyingCommercialCivilDefenseDocumentCommand request,
        CancellationToken cancellationToken
    )
    {
        var accompanyingCommercial = await accompanyingCommercialRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        accompanyingCommercial.CivilDefenseDocId = request.Model.CivilDefenseDocId;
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
