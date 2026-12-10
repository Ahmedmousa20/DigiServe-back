using core.Entities.Services.Meetings.Internships.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Internships.New;

public interface IInternshipRepository : IGenericRepository<Internship>
{
    Task<Internship> GetByIdForReviewByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Internship> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Internship> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default);
    Task<Internship> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Internship> GetByRequestNumberForUpdateAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
