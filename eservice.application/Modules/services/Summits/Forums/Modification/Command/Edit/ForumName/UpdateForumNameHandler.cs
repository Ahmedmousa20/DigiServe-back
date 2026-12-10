using System.Data;
using core.Entities.Services.Summit.Forums.Modification;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;

namespace services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumName;

internal class UpdateForumNameHandler(
    IGenericRepository<ForumModification> forumModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateForumNameCommand>
{
    public async Task Handle(
        UpdateForumNameCommand request,
        CancellationToken cancellationToken
    )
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
            var forumModification =
                await forumModificationRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            var inbox =
                await applicationInboxRequestRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException("Inbox not found");

            // Update ForumModification
            forumModification.NameAr = request.NameAr;
            forumModification.NameEn = request.NameEn;
            forumModification.ShortName = request.ShortName;
            forumModification.LastUpdateDate = DateTime.UtcNow;
            forumModification.LastUpdateUserId = userContext.ProfileId.Value;

            // Update Inbox
            inbox.NameAr = request.NameAr;
            inbox.NameEn = request.NameEn;
            inbox.ShortName = request.ShortName;
            inbox.LastUpdateDate = DateTime.UtcNow;
            inbox.LastUpdateUserId = userContext.ProfileId.Value;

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
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
