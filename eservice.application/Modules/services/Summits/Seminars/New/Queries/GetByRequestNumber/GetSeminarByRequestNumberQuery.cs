using core.Models.Services.Summit.Seminars;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Queries.GetByRequestNumber;

public sealed record GetSeminarByRequestNumberQuery(string RequestNumber) : IRequest<CreateSeminarModel>;
