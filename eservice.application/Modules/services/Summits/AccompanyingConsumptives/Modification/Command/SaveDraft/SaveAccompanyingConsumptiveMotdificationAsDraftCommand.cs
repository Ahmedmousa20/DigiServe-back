using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.SaveDraft;

public sealed record SaveAccompanyingConsumptiveMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
