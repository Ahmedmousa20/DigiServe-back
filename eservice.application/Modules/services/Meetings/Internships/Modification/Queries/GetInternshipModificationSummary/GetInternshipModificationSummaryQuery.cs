using core.Models.Services.Meetings.Internships.Modification.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Queries.GetInternshipModificationSummary;

public sealed record GetInternshipModificationSummaryQuery(string requestNumber)
    : IRequest<InternshipModificationSummaryReadModel?>;
