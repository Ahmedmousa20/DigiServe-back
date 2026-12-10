using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.AccompanyingCommercials.Modification;

public interface IAccompanyingCommercialModificationRepository : IGenericRepository<AccompanyingCommercialModification>
{
    Task<AccompanyingCommercialModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
}
