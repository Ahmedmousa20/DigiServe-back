using core.Entities.Services.Meetings.Lecture.Modification;
using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Lectures.Modification;

public interface ILectureModificationRepository : IGenericRepository<LectureModification>
{
    Task<LectureModificationSummaryReadModel?> GetLectureModificationSummaryAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<UpdateEmployeeModification?> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<LectureModification> GetByRequestNumberForMergeChangesAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<LectureModification> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<LectureModification> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken);
}
