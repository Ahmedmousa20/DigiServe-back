using core.Models.Payments;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Queries.GetById;

public sealed record GetServicePriceByIdQuery(int Id) : IRequest<ReadServicePriceModel>;
