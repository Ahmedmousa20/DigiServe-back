using integration.Models;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.UpdateCancellationRequest;

public sealed record UpdateCancellationApplicationInboxRequestCommand(FlowableCallbackModel Model) : IRequest;
