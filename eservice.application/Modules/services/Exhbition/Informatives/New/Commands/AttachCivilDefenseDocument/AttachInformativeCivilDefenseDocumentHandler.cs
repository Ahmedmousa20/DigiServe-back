using System.Net;
using eservice_api.Controllers.Shared;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Informatives.New;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.AttachCivilDefenseDocument;

internal sealed class AttachInformativeCivilDefenseDocumentHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IInformativeRepository informativeRepository,
    IWorkflowService workflowService
) : IRequestHandler<AttachInformativeCivilDefenseDocumentCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(
        AttachInformativeCivilDefenseDocumentCommand request,
        CancellationToken cancellationToken
    )
    {
        var informative = await informativeRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        informative.CivilDefenseDocId = request.Model.CivilDefenseDocId;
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
