using core.Models.Services;
using core.Models.Services.Cancellation.WriteModels;
using MediatR;

namespace services.Modules.services.Cancellation.Commend.Update;

public sealed record UpdateCancellationCommand(CreateCancellationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
