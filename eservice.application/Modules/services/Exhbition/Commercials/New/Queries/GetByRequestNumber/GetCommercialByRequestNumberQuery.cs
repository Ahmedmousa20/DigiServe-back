using core.Models.Services.Exhibition.Commercials.New.ReadModels;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Queries.GetByRequestNumber;

public sealed record GetCommercialByRequestNumberQuery(string RequestNumber) : IRequest<CommercialReadModel>;
