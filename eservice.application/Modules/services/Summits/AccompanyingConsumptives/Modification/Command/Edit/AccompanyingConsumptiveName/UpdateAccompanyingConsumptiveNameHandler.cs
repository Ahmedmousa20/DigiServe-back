using System.Data;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveName;
using AccompanyingConsumptiveModificationEntity = core.Entities.Services.Summit.AccompanyingConsumptives.Modification.AccompanyingConsumptiveModification;

namespace services.Modules.services.Exhbition.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveName;

public class UpdateAccompanyingConsumptiveNameHandler(
    IGenericRepository<AccompanyingConsumptiveModificationEntity> AccompanyingConsumptiveModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateAccompanyingConsumptiveNameCommand>
{
    public async Task Handle(UpdateAccompanyingConsumptiveNameCommand request, CancellationToken cancellationToken)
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
            var AccompanyingConsumptiveModification =
                await AccompanyingConsumptiveModificationRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            var inbox =
                await applicationInboxRequestRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException("Inbox not found");

            // Update names in both entities
            AccompanyingConsumptiveModification.NameAr = request.NameAr;
            AccompanyingConsumptiveModification.NameEn = request.NameEn;
            AccompanyingConsumptiveModification.ShortName = request.ShortName;
            AccompanyingConsumptiveModification.LastUpdateDate = DateTime.UtcNow;
            AccompanyingConsumptiveModification.LastUpdateUserId = userContext.ProfileId.Value;

            inbox.NameAr = request.NameAr;
            inbox.NameEn = request.NameEn;
            inbox.ShortName = request.ShortName;

            inbox.LastUpdateDate = DateTime.UtcNow;
            inbox.LastUpdateUserId = userContext.ProfileId.Value;

            AccompanyingConsumptiveModificationRepository.Update(AccompanyingConsumptiveModification);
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
