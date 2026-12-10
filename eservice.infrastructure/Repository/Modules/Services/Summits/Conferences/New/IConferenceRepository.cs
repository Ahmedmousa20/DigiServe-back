using core.Entities.Services.Summit.Conferences.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.Conferences.New;

public interface IConferenceRepository : IGenericRepository<Conference>
{
    Task<Conference> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<Conference> getDetailsByRequestNumber(string requestNumber, CancellationToken cancellationToken = default);
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
