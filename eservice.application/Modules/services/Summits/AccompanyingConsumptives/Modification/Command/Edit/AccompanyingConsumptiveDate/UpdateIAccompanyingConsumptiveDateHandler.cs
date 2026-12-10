using System.Data;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Quartz.Util;
using Services.Error;
using AccompanyingConsumptiveModificationEntity = core.Entities.Services.Summit.AccompanyingConsumptives.Modification.AccompanyingConsumptiveModification;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveDate;

public class UpdateAccompanyingConsumptiveDateHandler(
    IGenericRepository<AccompanyingConsumptiveModificationEntity> ConsumptiveModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateAccompanyingConsumptiveDateCommand>
{
    public async Task Handle(UpdateAccompanyingConsumptiveDateCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new BusinessValidationException("Request number is required");

        if (request.AccompanyingConsumptiveDate is null)
            throw new BusinessValidationException("ConsumptiveDate is required");

        // If you require both dates, validate them. Otherwise allow partial update.
        // Example: require IssueDateGregorian at least:
        if (request.AccompanyingConsumptiveDate.IssueDateGregorian is null)
            throw new BusinessValidationException("IssueDateGregorian is required");

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken
        );

        try
        {
            var ConsumptiveModification =
                await ConsumptiveModificationRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            var inbox =
                await applicationInboxRequestRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException("Inbox not found");

            // ===== Update ConsumptiveModification (ONLY the fields in this step) =====
            // Decide whether you want partial updates or overwrite.
            // Here: overwrite when value is provided (partial update friendly).
            var model = request.AccompanyingConsumptiveDate;

            if (model.IssueDateGregorian.HasValue)
                ConsumptiveModification.IssueDateGregorian = model.IssueDateGregorian.Value;

            if (model.DueDateGregorian.HasValue)
                ConsumptiveModification.DueDateGregorian = model.DueDateGregorian.Value;

            if (!model.IssueDateHijri.IsNullOrWhiteSpace())
                ConsumptiveModification.IssueDateHijri = model.IssueDateHijri!;
            if (!model.DueDateHijri.IsNullOrWhiteSpace())
                ConsumptiveModification.DueDateHijri = model.DueDateHijri!;

            if (model.TimeFrom.HasValue)
                ConsumptiveModification.TimeFrom = model.TimeFrom.Value;

            if (model.TimeTo.HasValue)
                ConsumptiveModification.TimeTo = model.TimeTo.Value;

            ConsumptiveModification.LastUpdateDate = DateTime.UtcNow;
            ConsumptiveModification.LastUpdateUserId = userContext.ProfileId.Value;

            // ===== Update Inbox (only if these columns exist in your entity) =====
            // If your inbox table stores these:
            if (model.IssueDateGregorian.HasValue)
                inbox.IssueDateGregorian = model.IssueDateGregorian.Value; // <- change property name if different

            if (model.DueDateGregorian.HasValue)
                inbox.DueDateGregorian = model.DueDateGregorian.Value; // <- change property name if different

            if (model.TimeFrom.HasValue)
                inbox.IssueAppointment = model.TimeFrom.Value; // <- change property name if different

            if (model.TimeTo.HasValue)
                inbox.DueAppointment = model.TimeTo.Value; // <- change property name if different

            inbox.LastUpdateDate = DateTime.UtcNow;
            inbox.LastUpdateUserId = userContext.ProfileId.Value;

            ConsumptiveModificationRepository.Update(ConsumptiveModification);
            applicationInboxRequestRepository.Update(inbox);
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
