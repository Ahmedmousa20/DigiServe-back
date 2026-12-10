using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;

namespace services.Modules.services.ApplicationInboxRequests.Commands.SetVisibility;

internal sealed class SetApplicationInboxRequestVisibilityHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<SetApplicationInboxRequestVisibilityCommand>
{
    public async Task Handle(SetApplicationInboxRequestVisibilityCommand request, CancellationToken cancellationToken)
    {
        var inboxRequest =
            await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == request.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

        inboxRequest.Visible = request.Visible;
        applicationInboxRequestRepository.Update(inboxRequest);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
