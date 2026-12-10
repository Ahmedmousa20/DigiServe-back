using core.Entities.Setting;
using core.Models.Services;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.EventReports;

public interface IEventReportRepository : IGenericRepository<EventReport>
{
    Task<EventReport?> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
    Task<bool> ExistsForUserAndRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
    Task<ReportBaseRequestReadModel?> GetReportHeaderDataByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<RelatedRequestsModel> GetRequestReport(string requestNumber, CancellationToken cancellationToken = default);
    Task<RequiredEventReportCheckModel> CheckUserOverdueRequiredReportAsync(
        CancellationToken cancellationToken = default
    );
}
