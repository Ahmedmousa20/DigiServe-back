using core.Entities.Services.Exhibition.Commercials.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Exhbition.Commercials.New;

public interface ICommercialRepository : IGenericRepository<Commercial>
{
    Task<Commercial> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<Commercial> getDetailsByRequestNumber(string requestNumber, CancellationToken cancellationToken = default);
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
