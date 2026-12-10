using core.Models.Services.Summit.Seminars.Modification;
using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Queries.GetDraft;

public record GetSeminarModificationDraftQuery(string RequestNumber) : IRequest<SeminarModificationConcatedModel>;
