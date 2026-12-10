using core.Models.Services.EventsReports.WriteModels;
using MediatR;

namespace services.Modules.services.EventsReports.Command.Create;

public sealed record CreateEventReportCommand(MainEventReportModel Model) : IRequest<MainEventReportModel>;
