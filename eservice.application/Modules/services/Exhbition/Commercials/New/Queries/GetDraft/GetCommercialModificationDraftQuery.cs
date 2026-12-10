using core.Models.Services.Exhibition.Commercials.Modification;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Queries.GetDraft;

public record GetCommercialModificationDraftQuery(string RequestNumber) : IRequest<CommercialModificationConcatedModel>;
