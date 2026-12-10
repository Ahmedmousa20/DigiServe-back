using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Commands.SaveDraft;
public sealed record SaveLectureModificationAsDraftCommand(SaveDraftModel Model) : IRequest;
