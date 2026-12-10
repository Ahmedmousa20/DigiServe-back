using core.Models.Services.Cancellation.WriteModels;
using MediatR;

namespace services.Modules.services.Cancellation.Queries.GetSaveDraft;
public record GetCancellationDraftQuery(string RequestNumber)
    : IRequest<CreateCancellationModel>;


