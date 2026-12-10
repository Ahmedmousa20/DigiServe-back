using core.Entities.Services.Summit.Seminars.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.Seminars.Modification;

public interface ISeminarModificationRepository : IGenericRepository<SeminarModification>
{
    Task<SeminarModification> GetByRequestNumber(string requestNumber, CancellationToken cancellationToken = default);
    Task<SeminarModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
