using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;

public interface IAccompanyingCommercialRepository : IGenericRepository<AccompanyingCommercial>
{
    Task<AccompanyingCommercial> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<AccompanyingCommercial> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
