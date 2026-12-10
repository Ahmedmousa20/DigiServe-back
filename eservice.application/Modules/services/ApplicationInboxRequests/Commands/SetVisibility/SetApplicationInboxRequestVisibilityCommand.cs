using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.SetVisibility;

public sealed record SetApplicationInboxRequestVisibilityCommand(string RequestNumber, bool Visible) : IRequest;
