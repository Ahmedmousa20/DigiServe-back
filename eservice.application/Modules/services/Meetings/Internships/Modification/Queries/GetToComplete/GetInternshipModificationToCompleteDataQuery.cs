using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Queries.GetToComplete;

public sealed record GetInternshipModificationToCompleteDataQuery(string RequestNumber)
    : IRequest<InternshipModificationRequirementsCompletionModel>;
