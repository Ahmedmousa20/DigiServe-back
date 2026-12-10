using core.Entities.Services.Summit.Forums.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.Forums.New;

public interface IForumRepository : IGenericRepository<Forum>
{
    Task<Forum> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<Forum> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
