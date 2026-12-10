using core.Entities.Services.Summit.Seminars.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.Seminars.New;

public interface ISeminarRepository : IGenericRepository<Seminar>
{
    Task<Seminar> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<Seminar> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
