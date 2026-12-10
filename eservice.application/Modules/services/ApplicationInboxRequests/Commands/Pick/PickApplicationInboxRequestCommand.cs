using Core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.Pick;

public sealed record PickApplicationInboxRequestCommand(string RequestNumber) : IRequest<StatusModel>;
