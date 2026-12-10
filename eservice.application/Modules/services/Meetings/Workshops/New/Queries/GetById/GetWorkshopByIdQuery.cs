using core.Models.services.Meetings.Workshops.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetById;

public sealed record GetWorkshopByIdQuery(int Id) : IRequest<WorkshopReadModel>;
