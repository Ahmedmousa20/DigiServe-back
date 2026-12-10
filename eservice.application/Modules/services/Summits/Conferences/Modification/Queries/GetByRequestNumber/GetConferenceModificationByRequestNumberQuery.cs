using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Queries.GetByRequestNumber;

public sealed record GetConferenceModificationByRequestNumberQuery(string requestNumber)
    : IRequest<ConferenceModificationCreateModel>;
