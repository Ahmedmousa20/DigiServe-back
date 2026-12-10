using core.Models.Services.Summit.Conferences.Modification;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Queries.GetDraft;

public record GetConferenceModificationDraftQuery(string RequestNumber) : IRequest<ConferenceModificationConcatedModel>;
