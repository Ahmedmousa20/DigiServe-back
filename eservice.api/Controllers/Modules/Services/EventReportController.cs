using System.Net;
using core.FilterParamsModels.EventReport;
using core.Models.Services.EventsReports.WriteModels;
using services.Modules.services.ApplicationInboxRequests.Queries.GetApplicationInboxReports;
using services.Modules.services.EventsReports.Command.Create;
using services.Modules.services.EventsReports.Queries.CheckUserOverdueRequiredReport;
using services.Modules.services.EventsReports.Queries.GetReportDataByRequestNumber;
using services.Modules.services.EventsReports.Queries.GetReportHeaderDataByRequestNumber;

namespace api.Controllers.Modules.Services;

[Route("api/event-report")]
[ApiController]
public class EventReportController : GenericController<EventReport, MainEventReportModel, BaseFilterParams>
{
    public EventReportController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetReportDataByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] MainEventReportModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new CreateEventReportCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("report-header/{requestNumber}")]
    public async Task<IActionResult> GetReportHeaderDataByRequestNumberQuery(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetReportHeaderDataByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("reports")]
    public async Task<ActionResult> GetApplicationInboxReports(
        [FromBody] EventReportFilterParams filter,
        [FromQuery] PagingAndSortingParams paging
    )
    {
        var result = await _mediator.Send(new GetApplicationInboxReportsQuery(filter, paging));

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("check-overdue-required-report")]
    public async Task<IActionResult> CheckUserOverdueRequiredReport(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new CheckUserOverdueRequiredReportQuery(), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
