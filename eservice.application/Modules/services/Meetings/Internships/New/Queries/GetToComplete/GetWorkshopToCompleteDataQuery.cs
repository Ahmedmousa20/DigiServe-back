using core.Models.Services.Meetings.Internships.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetToComplete;

public sealed record GetInternshipToCompleteDataQuery(string RequestNumber)
    : IRequest<InternshipRequirementsCompletionModel>;
