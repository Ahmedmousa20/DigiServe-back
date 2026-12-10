using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Command.SaveDraft;

public sealed record SaveSeminarMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
