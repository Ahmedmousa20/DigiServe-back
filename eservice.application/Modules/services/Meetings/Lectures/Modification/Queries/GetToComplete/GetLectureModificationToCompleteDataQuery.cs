using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetToComplete;

public sealed record GetLectureModificationToCompleteDataQuery(string RequestNumber)
    : IRequest<LectureModificationRequirementsCompletionModel>;
