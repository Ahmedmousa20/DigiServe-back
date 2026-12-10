using core.Models.Services.Meetings.Internships.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetDraft;

public sealed record GetInternshipDraftQuery(string RequestNumber) : IRequest<CreateInternshipModel>;
