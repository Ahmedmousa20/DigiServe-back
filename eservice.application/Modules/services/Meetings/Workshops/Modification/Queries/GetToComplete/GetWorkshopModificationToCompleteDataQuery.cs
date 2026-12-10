using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Queries.GetToComplete;

public sealed record GetWorkshopModificationToCompleteDataQuery(string RequestNumber)
    : IRequest<WorkshopModificationRequirementsCompletionModel>;
