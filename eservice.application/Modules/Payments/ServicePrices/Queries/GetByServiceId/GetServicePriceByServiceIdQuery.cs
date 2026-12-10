using core.Models.Payments;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Queries.GetByServiceId;

public sealed record GetServicePriceByServiceIdQuery(int serviceId, bool isLocal) : IRequest<ReadServicePriceModel>;
