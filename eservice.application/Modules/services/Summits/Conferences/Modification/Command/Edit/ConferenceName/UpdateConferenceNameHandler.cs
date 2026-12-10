using System.Data;
using core.Entities.Services.Summit.Conferences.Modification;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceName;

public class UpdateConferenceNameHandler(
    IGenericRepository<ConferenceModification> conferenceModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateConferenceNameCommand>
{
    public async Task Handle(UpdateConferenceNameCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new BusinessValidationException("Request number is required");

        if (string.IsNullOrWhiteSpace(request.NameAr))
            throw new BusinessValidationException("Arabic name is required");

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken
        );

        try
        {
            // Get the entities
            var conferenceModification =
                await conferenceModificationRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            var inbox =
                await applicationInboxRequestRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException("Inbox not found");

            // Update names in both entities
            conferenceModification.NameAr = request.NameAr;
            conferenceModification.NameEn = request.NameEn;
            conferenceModification.ShortName = request.ShortName;
            conferenceModification.LastUpdateDate = DateTime.UtcNow;
            conferenceModification.LastUpdateUserId = userContext.ProfileId.Value;

            inbox.NameAr = request.NameAr;
            inbox.NameEn = request.NameEn;
            inbox.ShortName = request.ShortName;

            inbox.LastUpdateDate = DateTime.UtcNow;
            inbox.LastUpdateUserId = userContext.ProfileId.Value;

            conferenceModificationRepository.Update(conferenceModification);
            applicationInboxRequestRepository.Update(inbox);
            // Save changes
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new BusinessValidationException(
                "The record has been modified by another user. Please refresh and try again."
            );
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
