using System.Data;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using ConsumptiveModificationEntity = core.Entities.Services.Exhibition.Consumptives.Modification.ConsumptiveModification;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveName;

public class UpdateConsumptiveNameHandler(
    IGenericRepository<ConsumptiveModificationEntity> ConsumptiveModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateConsumptiveNameCommand>
{
    public async Task Handle(UpdateConsumptiveNameCommand request, CancellationToken cancellationToken)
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

            // Update names in both entities
            ConsumptiveModification.NameAr = request.NameAr;
            ConsumptiveModification.NameEn = request.NameEn;
            ConsumptiveModification.ShortName = request.ShortName;
            ConsumptiveModification.LastUpdateDate = DateTime.UtcNow;
            ConsumptiveModification.LastUpdateUserId = userContext.ProfileId.Value;

            inbox.NameAr = request.NameAr;
            inbox.NameEn = request.NameEn;
            inbox.ShortName = request.ShortName;

            inbox.LastUpdateDate = DateTime.UtcNow;
            inbox.LastUpdateUserId = userContext.ProfileId.Value;

            ConsumptiveModificationRepository.Update(ConsumptiveModification);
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
