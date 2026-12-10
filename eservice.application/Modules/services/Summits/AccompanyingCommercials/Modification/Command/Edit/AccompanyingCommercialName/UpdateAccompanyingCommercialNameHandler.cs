using System.Data;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialName;
using AccompanyingCommercialModificationEntity = core.Entities.Services.Summit.AccompanyingCommercials.Modification.AccompanyingCommercialModification;

namespace services.Modules.services.Exhbition.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialName;

public class UpdateAccompanyingCommercialNameHandler(
    IGenericRepository<AccompanyingCommercialModificationEntity> AccompanyingCommercialModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateAccompanyingCommercialNameCommand>
{
    public async Task Handle(UpdateAccompanyingCommercialNameCommand request, CancellationToken cancellationToken)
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
            var AccompanyingCommercialModification =
                await AccompanyingCommercialModificationRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            var inbox =
                await applicationInboxRequestRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException("Inbox not found");

            // Update names in both entities
            AccompanyingCommercialModification.NameAr = request.NameAr;
            AccompanyingCommercialModification.NameEn = request.NameEn;
            AccompanyingCommercialModification.ShortName = request.ShortName;
            AccompanyingCommercialModification.LastUpdateDate = DateTime.UtcNow;
            AccompanyingCommercialModification.LastUpdateUserId = userContext.ProfileId.Value;

            inbox.NameAr = request.NameAr;
            inbox.NameEn = request.NameEn;
            inbox.ShortName = request.ShortName;

            inbox.LastUpdateDate = DateTime.UtcNow;
            inbox.LastUpdateUserId = userContext.ProfileId.Value;

            AccompanyingCommercialModificationRepository.Update(AccompanyingCommercialModification);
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
