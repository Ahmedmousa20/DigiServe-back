using integration.Models;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.UpdateVisaRequest;

public sealed record UpdateVisaApplicationInboxRequestCommand(FlowableCallbackModel Model) : IRequest;
