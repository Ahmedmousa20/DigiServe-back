using core.Models.services.Meetings.Lectures.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetToComplete;

public sealed record GetLectureToCompleteDataQuery(string RequestNumber) : IRequest<LectureRequirementsCompletionModel>;
