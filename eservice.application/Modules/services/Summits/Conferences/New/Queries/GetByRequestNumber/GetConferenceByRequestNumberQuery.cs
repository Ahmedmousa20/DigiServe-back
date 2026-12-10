using core.Models.Services.Summit.Conferences;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Queries.GetByRequestNumber;

public sealed record GetConferenceByRequestNumberQuery(string RequestNumber) : IRequest<CreateConferenceModel>;
