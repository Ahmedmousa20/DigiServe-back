using core.Models.Services.Summit.Seminars.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Queries.GetByRequestNumber;

public sealed record GetSeminarModificationByRequestNumberQuery(string requestNumber)
    : IRequest<SeminarModificationCreateModel>;
