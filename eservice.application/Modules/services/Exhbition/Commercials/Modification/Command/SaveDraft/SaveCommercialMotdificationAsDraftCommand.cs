using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Command.SaveDraft;

public sealed record SaveCommercialMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
