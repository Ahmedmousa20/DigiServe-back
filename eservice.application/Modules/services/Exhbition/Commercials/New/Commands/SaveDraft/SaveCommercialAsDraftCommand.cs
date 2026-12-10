using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.SaveDraft;

public sealed record SaveCommercialAsDraftCommand(SaveDraftModel Model) : IRequest;
