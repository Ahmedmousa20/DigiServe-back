using core.Entities.Services.Meetings.Workshops.Modification;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Workshops.Modification;

public interface IWorkshopModificationRepository : IGenericRepository<WorkshopModification>
{
    Task<WorkshopModificationSummaryReadModel?> GetWorkshopModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<WorkshopModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<WorkshopModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<WorkshopModification> GetByRequestNumberForPreviewAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<WorkshopModification> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken);
}
