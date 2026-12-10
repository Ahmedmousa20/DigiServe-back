using System.Net;
using eservice_api.Controllers.Shared;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Summits.Forums.New;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.Forums.New.Commands.AttachCivilDefenseDocument;

internal sealed class AttachForumCivilDefenseDocumentHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IForumRepository forumRepository,
    IWorkflowService workflowService
) : IRequestHandler<AttachForumCivilDefenseDocumentCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(
        AttachForumCivilDefenseDocumentCommand request,
        CancellationToken cancellationToken
    )
    {
        var forum = await forumRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        forum.CivilDefenseDocId = request.Model.CivilDefenseDocId;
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
