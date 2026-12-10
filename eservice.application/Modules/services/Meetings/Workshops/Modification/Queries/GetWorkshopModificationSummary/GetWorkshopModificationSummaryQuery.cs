using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Queries.GetWorkshopModificationSummary;

public sealed record GetWorkshopModificationSummaryQuery(string requestNumber)
    : IRequest<WorkshopModificationSummaryReadModel?>;
