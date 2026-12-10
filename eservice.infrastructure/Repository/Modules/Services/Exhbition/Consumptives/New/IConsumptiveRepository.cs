using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Exhbition.Consumptives.New;

public interface IConsumptiveRepository : IGenericRepository<Consumptive>
{
    Task<Consumptive> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<Consumptive> getDetailsByRequestNumber(string requestNumber, CancellationToken cancellationToken = default);

    Task<Consumptive> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );

    Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
