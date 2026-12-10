using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Models.Services.Meetings.Gatherings.Modification.ReadModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Gatherings.Modification;

public interface IGatheringModificationRepository : IGenericRepository<GatheringModification>
{
    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<GatheringModificationSummaryReadModel?> GetGatheringModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    );
    Task<GatheringModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<GatheringModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<GatheringModification> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken);
}
