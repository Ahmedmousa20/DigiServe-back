using core.Models.Services.Exhibition.Informatives.New.ReadModels;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Queries.GetById;

public sealed record GetInformativeByRequestNumberQuery(string RequestNumber) : IRequest<InformativeReadModel>;
