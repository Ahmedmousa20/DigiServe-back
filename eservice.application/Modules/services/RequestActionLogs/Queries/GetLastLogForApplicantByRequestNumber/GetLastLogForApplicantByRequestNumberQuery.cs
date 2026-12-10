using core.Models.Services.RequestActionLogs;
using MediatR;

namespace services.Modules.services.RequestActionLogs.Queries.GetLastLogForApplicantByRequestNumber;

public sealed record GetLastLogForApplicantByRequestNumberQuery(string requestNumber)
    : IRequest<RequestActionLogModel> { }
