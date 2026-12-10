using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.RegenerateLicense;

public sealed record RegenerateLicenseCommand(string RequestNumber) : IRequest;
