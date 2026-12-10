using integration.Models;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.UpdateNewRequest;

public sealed record UpdateNewApplicationInboxRequestCommand(FlowableCallbackModel Model) : IRequest;
