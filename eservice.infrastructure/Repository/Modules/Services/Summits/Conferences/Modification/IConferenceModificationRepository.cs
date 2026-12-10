using core.Entities.Services.Summit.Conferences.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.Conferences.Modification;

public interface IConferenceModificationRepository : IGenericRepository<ConferenceModification>
{
    Task<ConferenceModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<ConferenceModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
