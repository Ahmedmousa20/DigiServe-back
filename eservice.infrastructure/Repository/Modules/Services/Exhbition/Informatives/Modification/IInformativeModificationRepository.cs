using core.Entities.Services.Exhibition.Informatives.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Exhbition.Informatives.Modification;

public interface IInformativeModificationRepository : IGenericRepository<InformativeModification>
{
    Task<InformativeModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<InformativeModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
