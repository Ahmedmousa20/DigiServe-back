using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.SaveDraft;
public sealed record SaveWorkshopModificationAsDraftCommand(SaveDraftModel Model) : IRequest;
