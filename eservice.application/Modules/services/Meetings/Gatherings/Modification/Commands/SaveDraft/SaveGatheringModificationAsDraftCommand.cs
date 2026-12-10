using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.SaveDraft;

public sealed record SaveGatheringModificationAsDraftCommand(SaveDraftModel Model) : IRequest;
