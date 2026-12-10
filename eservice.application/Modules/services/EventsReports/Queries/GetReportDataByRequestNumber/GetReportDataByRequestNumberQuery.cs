using core.Models.Services.EventsReports.ReadModels;
using MediatR;

namespace services.Modules.services.EventsReports.Queries.GetReportDataByRequestNumber;

public sealed record GetReportDataByRequestNumberQuery(string RequestNumber) : IRequest<EventReportWrapperModel>;
