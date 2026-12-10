using core.Models.services;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Commands.SaveDraft;

public sealed record SaveSeminarAsDraftCommand(SaveDraftModel Model) : IRequest;
