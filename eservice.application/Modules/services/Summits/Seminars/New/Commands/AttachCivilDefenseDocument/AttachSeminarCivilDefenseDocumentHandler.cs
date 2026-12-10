using System.Net;
using eservice_api.Controllers.Shared;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Summits.Seminars.New;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.Seminars.New.Commands.AttachCivilDefenseDocument;

internal sealed class AttachSeminarCivilDefenseDocumentHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ISeminarRepository seminarRepository,
    IWorkflowService workflowService
) : IRequestHandler<AttachSeminarCivilDefenseDocumentCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(
        AttachSeminarCivilDefenseDocumentCommand request,
        CancellationToken cancellationToken
    )
    {
        var seminar = await seminarRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        seminar.CivilDefenseDocId = request.Model.CivilDefenseDocId;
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
