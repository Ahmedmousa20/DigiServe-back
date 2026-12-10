using core.Models.Services;
using MediatR;

namespace services.Modules.services.ServicesCalenders.Queries.GetById;

public sealed record GetServicesCalenderByIdQuery(int Id) : IRequest<ServicesCalenderModel>;
