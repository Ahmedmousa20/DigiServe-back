using MediatR;

namespace services.Modules.services.RequestActionLogs.Queries.GetLastLogByRequestNumber;

public sealed record GetLastLogByRequestNumberQuery(string requestNumber) : IRequest<object> { }
