using core.Entities.Services.Meetings.Lecture.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Lectures.New;

public interface ILectureRepository : IGenericRepository<Lecture>
{
    Task<Lecture> GetByIdForReviewByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Lecture> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Lecture> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default);
    Task<Lecture> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Lecture> GetByRequestNumberForUpdateAsync(string requestNumber, CancellationToken cancellationToken = default);

    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
