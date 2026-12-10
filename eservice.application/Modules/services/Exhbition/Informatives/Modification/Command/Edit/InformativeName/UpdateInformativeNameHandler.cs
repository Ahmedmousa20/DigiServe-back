using System.Data;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialName;
using InformativeModificationEntity = core.Entities.Services.Exhibition.Informatives.Modification.InformativeModification;

namespace services.Modules.services.Exhbition.Informatives.Modification.Command.Edit.InformativeName;

public class UpdateInformativeNameHandler(
    IGenericRepository<InformativeModificationEntity> InformativeModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<UpdateInformativeNameCommand>
{
    public async Task Handle(UpdateInformativeNameCommand request, CancellationToken cancellationToken)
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
            var InformativeModification =
                await InformativeModificationRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    cancellationToken
                ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);

            // Update names in both entities
            InformativeModification.NameAr = request.NameAr;
            InformativeModification.NameEn = request.NameEn;
            InformativeModification.LastUpdateDate = DateTime.UtcNow;
            InformativeModification.LastUpdateUserId = userContext.ProfileId.Value;

            InformativeModificationRepository.Update(InformativeModification);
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
