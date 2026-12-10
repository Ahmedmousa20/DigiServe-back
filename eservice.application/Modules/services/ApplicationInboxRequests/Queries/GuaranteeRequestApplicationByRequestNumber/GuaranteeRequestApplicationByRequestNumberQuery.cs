using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;

public sealed record GuaranteeRequestApplicationByRequestNumberQuery(
    string RequestNumber,
    ApplicationProcessType ProcessId
) : IRequest;
