using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.Modification;

public interface IAccompanyingConsumptiveModificationRepository
    : IGenericRepository<AccompanyingConsumptiveModification>
{
    Task<AccompanyingConsumptiveModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<AccompanyingConsumptiveModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
