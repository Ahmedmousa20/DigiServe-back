using MediatR;

namespace services.Modules.Authentication.Commands.Logout;

public sealed record LogoutCommand() : IRequest;
