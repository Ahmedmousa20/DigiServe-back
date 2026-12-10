using core.Models.Services.Exhibition.Informatives.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Queries.GetDraft;

public record GetInformativeModificationDraftQuery(string RequestNumber)
    : IRequest<InformativeModificationConcatedModel>;
