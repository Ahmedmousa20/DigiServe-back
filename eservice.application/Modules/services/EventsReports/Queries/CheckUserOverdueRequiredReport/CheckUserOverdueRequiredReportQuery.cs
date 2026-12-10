using core.Models.Services.EventsReports.ReadModels;
using MediatR;

namespace services.Modules.services.EventsReports.Queries.CheckUserOverdueRequiredReport;

public record CheckUserOverdueRequiredReportQuery() : IRequest<RequiredEventReportCheckModel>;
