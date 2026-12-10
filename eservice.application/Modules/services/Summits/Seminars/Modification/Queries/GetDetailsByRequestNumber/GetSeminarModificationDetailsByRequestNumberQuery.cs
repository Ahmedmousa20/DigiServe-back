using core.Models.Services.Summit.Seminars.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Queries.GetDetailsByRequestNumber;

public sealed record GetSeminarModificationDetailsByRequestNumberQuery(string requestNumber)
    : IRequest<SeminarModificationConcatedModel>;
