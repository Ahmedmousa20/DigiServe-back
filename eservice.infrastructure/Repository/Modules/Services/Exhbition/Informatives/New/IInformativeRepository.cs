using core.Entities.Services.Exhibition.Informatives.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Exhbition.Informatives.New;

public interface IInformativeRepository : IGenericRepository<Informative>
{
    Task<Informative> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
