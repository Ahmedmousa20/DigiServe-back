using core.Models.Services.Meetings.Lectures.New.WriteModels.Internal;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.UpdateInternal;

public sealed record UpdateLectureInternalCommend(UpdateInternalLectureModel Model) : IRequest;

public sealed record UpdateLectureModificationInternalCommend(UpdateInternalLectureModel Model) : IRequest;
