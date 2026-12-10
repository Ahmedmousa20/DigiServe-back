using core.Models.services.Meetings.Workshops.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetToComplete;

public sealed record GetWorkshopToCompleteDataQuery(string RequestNumber)
    : IRequest<WorkshopRequirementsCompletionModel>;
