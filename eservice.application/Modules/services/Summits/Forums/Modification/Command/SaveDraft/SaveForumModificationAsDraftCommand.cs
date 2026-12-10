using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Command.SaveDraft;

public sealed record SaveForumModificationAsDraftCommand(SaveDraftModel Model) : IRequest;
