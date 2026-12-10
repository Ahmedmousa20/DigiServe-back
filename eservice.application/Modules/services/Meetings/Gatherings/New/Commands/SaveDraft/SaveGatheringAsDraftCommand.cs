using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.SaveDraft;

public sealed record SaveGatheringAsDraftCommand(SaveDraftModel Model) : IRequest;
