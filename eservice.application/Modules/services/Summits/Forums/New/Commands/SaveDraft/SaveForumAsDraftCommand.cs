using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Commands.SaveDraft;

public sealed record SaveForumAsDraftCommand(SaveDraftModel Model) : IRequest;
