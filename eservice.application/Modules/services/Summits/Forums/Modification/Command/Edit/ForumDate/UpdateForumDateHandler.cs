using System.Data;
using core.Entities.Services.Summit.Forums.Modification;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Quartz.Util;
using Services.Error;

namespace services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumDate;

internal class UpdateForumDateHandler(
    IGenericRepository<ForumModification> forumModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateForumDateCommand>
{
    public async Task Handle(UpdateForumDateCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new BusinessValidationException("Request number is required");

        if (request.ForumDate is null)
            throw new BusinessValidationException("ForumDate is required");

        // Require at least IssueDateGregorian
        if (request.ForumDate.IssueDateGregorian is null)
            throw new BusinessValidationException("IssueDateGregorian is required");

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

            var model = request.ForumDate;

            // ===== Update ForumModification =====
            if (model.IssueDateGregorian.HasValue)
                forumModification.IssueDateGregorian = model.IssueDateGregorian.Value;

            if (model.DueDateGregorian.HasValue)
                forumModification.DueDateGregorian = model.DueDateGregorian.Value;

            if (!model.IssueDateHijri.IsNullOrWhiteSpace())
                forumModification.IssueDateHijri = model.IssueDateHijri!;
            if (!model.DueDateHijri.IsNullOrWhiteSpace())
                forumModification.DueDateHijri = model.DueDateHijri!;

            if (model.TimeFrom.HasValue)
                forumModification.TimeFrom = model.TimeFrom.Value;

            if (model.TimeTo.HasValue)
                forumModification.TimeTo = model.TimeTo.Value;

            forumModification.LastUpdateDate = DateTime.UtcNow;
            forumModification.LastUpdateUserId = userContext.ProfileId.Value;

            // ===== Update Inbox =====
            if (model.IssueDateGregorian.HasValue)
                inbox.IssueDateGregorian = model.IssueDateGregorian.Value;

            if (model.DueDateGregorian.HasValue)
                inbox.DueDateGregorian = model.DueDateGregorian.Value;

            if (model.TimeFrom.HasValue)
                inbox.IssueAppointment = model.TimeFrom.Value;

            if (model.TimeTo.HasValue)
                inbox.DueAppointment = model.TimeTo.Value;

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
