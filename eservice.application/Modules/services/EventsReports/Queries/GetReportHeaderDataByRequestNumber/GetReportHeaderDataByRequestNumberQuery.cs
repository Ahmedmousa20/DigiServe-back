using core.Models.Services.EventsReports.ReadModels;
using MediatR;

namespace services.Modules.services.EventsReports.Queries.GetReportHeaderDataByRequestNumber;

public sealed record GetReportHeaderDataByRequestNumberQuery(string RequestNumber)
    : IRequest<ReportBaseRequestReadModel>;
