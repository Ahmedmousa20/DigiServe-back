using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Commands.SaveDraft;

public sealed record SaveConferenceAsDraftCommand(SaveDraftModel Model) : IRequest;
