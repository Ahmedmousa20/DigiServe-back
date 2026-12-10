using core.Entities.Services.Meetings.Internships.Modification;
using core.Models.Services.Meetings.Internships.Modification.ReadModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Internships.Modification;

public interface IInternshipModificationRepository : IGenericRepository<InternshipModification>
{
    Task<InternshipModificationSummaryReadModel> GetInternshipModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<InternshipModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<InternshipModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<InternshipModification> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken);
}
