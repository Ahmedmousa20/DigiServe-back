using core.Models.services.Meetings.Lectures.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetById;

public sealed record GetLectureByIdQuery(int Id) : IRequest<LectureReadModel>;
