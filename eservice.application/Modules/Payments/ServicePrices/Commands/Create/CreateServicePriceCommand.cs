using core.Models.Payments;
using MediatR;

namespace services.Modules.Payments.ServicePrices.Commands.Create;

public sealed record CreateServicePriceCommand(WriteServicePriceModel Model) : IRequest<ReadServicePriceModel>;
