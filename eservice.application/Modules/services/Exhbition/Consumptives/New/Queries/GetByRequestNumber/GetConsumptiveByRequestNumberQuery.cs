using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Queries.GetByRequestNumber;

public sealed record GetConsumptiveByRequestNumberQuery(string RequestNumber) : IRequest<CreateConsumptiveModel>;
