using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Command.SaveDraft;

public sealed record SaveConferenceMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
