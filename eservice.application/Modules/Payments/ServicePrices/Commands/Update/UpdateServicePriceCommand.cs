using core.Models.Payments;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Commands.Update;

public sealed record UpdateServicePriceCommand(WriteServicePriceModel Model) : IRequest<ReadServicePriceModel>;
