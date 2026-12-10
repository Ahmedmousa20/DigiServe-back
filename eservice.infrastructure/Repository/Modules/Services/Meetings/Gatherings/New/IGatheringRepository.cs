using core.Entities.Services.Meetings.Gatherings.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;
using ServiceEntity = core.Entities.Master.Service;

namespace infra.Repository.Modules.Services.Meetings.Gatherings.New;

public interface IGatheringRepository : IGenericRepository<Gathering>
{
    Task<ServiceEntity> GetServiceByGatheringIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Gathering> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default);

    Task<Gathering> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Gathering> GetByIdForReviewAsync(int id, CancellationToken cancellationToken = default);
    Task<Gathering> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<Gathering> GetByRequestNumberForUpdateAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
