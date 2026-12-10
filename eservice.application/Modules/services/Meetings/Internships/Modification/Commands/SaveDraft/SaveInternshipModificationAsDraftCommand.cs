using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.SaveDraft;
public sealed record SaveInternshipModificationAsDraftCommand(SaveDraftModel Model) : IRequest;
