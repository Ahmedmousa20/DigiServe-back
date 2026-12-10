using core.Entities.Services.Exhibition.Consumptives.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;

public interface IConsumptiveModificationRepository : IGenericRepository<ConsumptiveModification>
{
    Task<ConsumptiveModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<ConsumptiveModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
