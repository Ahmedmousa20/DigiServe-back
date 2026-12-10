using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetLectureModificationSummary;

public sealed record GetLectureModificationSummaryQuery(string requestNumber)
    : IRequest<LectureModificationSummaryReadModel?>;
