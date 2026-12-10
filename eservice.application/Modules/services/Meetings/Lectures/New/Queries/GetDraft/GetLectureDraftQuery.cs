using core.Models.services.Meetings.Lectures.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetDraft;

public sealed record GetLectureDraftQuery(string RequestNumber) : IRequest<CreateLectureModel>;
