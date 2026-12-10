using core.Models.Services;
using MediatR;

namespace services.Modules.services.ServicesCalenders.Queries.GetByRequestNumber;

public sealed record GetServicesCalenderByRequestNumberQuery(string RequestNumber)
    : IRequest<IEnumerable<ServicesCalenderModel>>;
