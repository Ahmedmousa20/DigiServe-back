using core.Models.services.Meetings.Workshops.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetByRequestNumber;

public sealed record GetWorkshopByRequestNumberQuery(string RequestNumber) : IRequest<WorkshopReadModel>;
