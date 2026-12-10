using core.Models.Services.Meetings.Internships.New.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetById;

public sealed record GetInternshipByIdQuery(int Id) : IRequest<InternshipReadModel>;
