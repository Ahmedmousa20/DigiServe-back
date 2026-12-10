using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.SaveDraft;

public sealed record SaveAccompanyingConsumptiveAsDraftCommand(SaveDraftModel Model) : IRequest;
