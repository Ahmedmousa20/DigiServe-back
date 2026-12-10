using core.Models.Services.Meetings.Internships.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetByRequestNumber;

public sealed record GetInternshipByRequestNumberQuery(string RequestNumber) : IRequest<InternshipReadModel>;
