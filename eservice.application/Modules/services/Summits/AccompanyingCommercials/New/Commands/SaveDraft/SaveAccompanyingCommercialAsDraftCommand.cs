using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.SaveDraft;

public sealed record SaveAccompanyingCommercialAsDraftCommand(SaveDraftModel Model) : IRequest;
