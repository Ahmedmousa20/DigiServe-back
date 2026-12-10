using Core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.AssignToEmployee;

public sealed record AssignApplicationInboxRequestToEmployeeCommand(string RequestNumber, string UserId)
    : IRequest<StatusModel>;
