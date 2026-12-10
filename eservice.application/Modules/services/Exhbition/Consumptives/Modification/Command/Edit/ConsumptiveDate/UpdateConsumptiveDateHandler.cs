using System.Data;
using AutoMapper;
using core.Entities.Services.Exhibition.Consumptives.Modification;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Quartz.Util;
using Services.Error;
using ConsumptiveModificationEntity = core.Entities.Services.Exhibition.Consumptives.Modification.ConsumptiveModification;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveDate;

public class UpdateConsumptiveDateHandler(
    IGenericRepository<ConsumptiveModificationEntity> ConsumptiveModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    IGenericRepository<ConsumptiveModificationDates> ConsumptiveDatesRepository,
    IMapper mapper
) : IRequestHandler<UpdateConsumptiveDateCommand>
{
    public async Task Handle(UpdateConsumptiveDateCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new BusinessValidationException("Request number is required");

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken
        );

        try
        {
            var ConsumptiveModification =
                (
                    await ConsumptiveModificationRepository.GetWithIncludesAndConditionAsync(
                        x => x.RequestNumber == request.RequestNumber,
                        x => x.ConsumptiveDates
                    )
                ).FirstOrDefault() ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            var inbox =
                await applicationInboxRequestRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException("Inbox not found");

            // ===== Update ConsumptiveModification (ONLY the fields in this step) =====
            // Decide whether you want partial updates or overwrite.
            // Here: overwrite when value is provided (partial update friendly).
            var model = request.ConsumptiveDate;
            var isSeparateDays = model.IsEventHeldOnSeparateDays == true;

            if (isSeparateDays)
            {
                // Switching to separate days: the continuous period no longer applies.
                ConsumptiveModification.IssueDateGregorian = null;
                ConsumptiveModification.DueDateGregorian = null;
                ConsumptiveModification.IssueDateHijri = null;
                ConsumptiveModification.DueDateHijri = null;
            }
            else
            {
                if (model.IssueDateGregorian.HasValue)
                    ConsumptiveModification.IssueDateGregorian = model.IssueDateGregorian.Value;

                if (model.DueDateGregorian.HasValue)
                    ConsumptiveModification.DueDateGregorian = model.DueDateGregorian.Value;

                if (!model.IssueDateHijri.IsNullOrWhiteSpace())
                    ConsumptiveModification.IssueDateHijri = model.IssueDateHijri!;
                if (!model.DueDateHijri.IsNullOrWhiteSpace())
                    ConsumptiveModification.DueDateHijri = model.DueDateHijri!;
            }

            if (model.TimeFrom.HasValue)
                ConsumptiveModification.TimeFrom = model.TimeFrom.Value;

            if (model.TimeTo.HasValue)
                ConsumptiveModification.TimeTo = model.TimeTo.Value;

            ConsumptiveModification.IsEventHeldOnSeparateDays = model.IsEventHeldOnSeparateDays;

            if (model.TotalDays.HasValue)
                ConsumptiveModification.TotalDays = model.TotalDays;

            // Separate-day periods are always replaced; switching to continuous days leaves none.
            ConsumptiveDatesRepository.RemoveRange(ConsumptiveModification.ConsumptiveDates);
            ConsumptiveModification.ConsumptiveDates = new List<ConsumptiveModificationDates>();
            if (isSeparateDays)
            {
                var consumptiveDates = mapper.Map<IList<ConsumptiveModificationDates>>(model.ConsumptiveDates);
                consumptiveDates.ToList().ForEach(date => date.Id = 0);
                ConsumptiveModification.ConsumptiveDates = consumptiveDates;
            }

            ConsumptiveModification.LastUpdateDate = DateTime.UtcNow;
            ConsumptiveModification.LastUpdateUserId = userContext.ProfileId.Value;

            // ===== Update Inbox (only if these columns exist in your entity) =====
            // If your inbox table stores these:
            if (isSeparateDays)
            {
                inbox.IssueDateGregorian = null;
                inbox.DueDateGregorian = null;
                inbox.IssueDateHijri = null;
                inbox.DueDateHijri = null;
            }
            else
            {
                if (model.IssueDateGregorian.HasValue)
                    inbox.IssueDateGregorian = model.IssueDateGregorian.Value; // <- change property name if different

                if (model.DueDateGregorian.HasValue)
                    inbox.DueDateGregorian = model.DueDateGregorian.Value; // <- change property name if different
            }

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
