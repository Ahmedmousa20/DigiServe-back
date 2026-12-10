using core.Models.Services;
using core.Models.Services.Cancellation.WriteModels;
using MediatR;

namespace services.Modules.services.Cancellation.Commend.Create;

public sealed record CreateCancellationCommand(CreateCancellationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
