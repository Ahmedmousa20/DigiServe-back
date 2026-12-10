using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.SaveDraft;

public sealed record SaveAccompanyingCommercialMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
