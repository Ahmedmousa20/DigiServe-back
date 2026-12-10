using integration.Models;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.UpdateModificationRequest;

public sealed record UpdateModificationApplicationInboxRequestCommand(ModificationFlowableCallbackModel Model)
    : IRequest;
