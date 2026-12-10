using core.Entities.Services.CancellationRequest;
using core.Models.Services.Cancellation.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Cancellation;

public interface ICancellationRepository : IGenericRepository<CancellationRequest>
{
    Task<CancellationReadModel?> GetCancellationDetailsAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
}
