using core.Models.Services.EventsReports.ReadModels;
using infra.Repository.Modules.Services.EventReports;
using MediatR;

namespace services.Modules.services.EventsReports.Queries.CheckUserOverdueRequiredReport;

internal class CheckUserOverdueRequiredReportHandler(IEventReportRepository eventReportRepository)
    : IRequestHandler<CheckUserOverdueRequiredReportQuery, RequiredEventReportCheckModel>
{
    public Task<RequiredEventReportCheckModel> Handle(
        CheckUserOverdueRequiredReportQuery request,
        CancellationToken cancellationToken
    )
    {
        return eventReportRepository.CheckUserOverdueRequiredReportAsync(cancellationToken);
    }
}
