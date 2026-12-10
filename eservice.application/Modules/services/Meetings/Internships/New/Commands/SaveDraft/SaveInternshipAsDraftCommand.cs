using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.SaveDraft;

public sealed record SaveInternshipAsDraftCommand(SaveDraftModel Model) : IRequest;
