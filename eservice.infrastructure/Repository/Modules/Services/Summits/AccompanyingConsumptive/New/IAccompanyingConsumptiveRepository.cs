using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;

public interface IAccompanyingConsumptiveRepository : IGenericRepository<AccompanyingConsumptive>
{
    Task<AccompanyingConsumptive> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<AccompanyingConsumptive> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
