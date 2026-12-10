using core.Entities.Services.Exhibition.Commercials.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Exhbition.Commercials.Modification;

public interface ICommercialModificationRepository : IGenericRepository<CommercialModification>
{
    Task<CommercialModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<CommercialModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
