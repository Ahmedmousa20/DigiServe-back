using core.Entities.Services.Meetings.Workshops;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Meetings.Workshops.New;

public interface IWorkshopRepository : IGenericRepository<Workshop>
{
    Task<Workshop> GetByIdForReviewByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Workshop> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Workshop> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default);
    Task<Workshop> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Workshop> GetByRequestNumberForUpdateAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
