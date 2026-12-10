using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Commands.SaveDraft;

public sealed record SaveWorkshopAsDraftCommand(SaveDraftModel Model) : IRequest;
