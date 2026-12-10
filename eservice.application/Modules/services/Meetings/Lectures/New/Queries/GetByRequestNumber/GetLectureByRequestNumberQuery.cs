using core.Models.services.Meetings.Lectures.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetByRequestNumber;

public sealed record GetLectureByRequestNumberQuery(string RequestNumber) : IRequest<LectureReadModel>;
