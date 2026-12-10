using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Queries.GetDetailsByRequestNumber;

public sealed record GetConferenceModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<ConferenceModificationConcatedModel>;
