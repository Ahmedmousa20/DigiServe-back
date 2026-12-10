using core.Models.services;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.SaveDraft;

public sealed record SaveLectureAsDraftCommand(SaveDraftModel Model) : IRequest;
