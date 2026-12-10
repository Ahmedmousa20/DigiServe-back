using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.Awarenesses.Commands.SaveDraft;

public sealed record SaveAwarenessAsDraftCommand(SaveDraftModel Model) : IRequest;
