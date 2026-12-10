using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Governmentals.Commands.Update;

public sealed record UpdateGovernmentalCommand(int LinkedAccountId, WriteGovernmentalModel Model)
    : IRequest<ApiResponse<ReadGovernmentalModel>>;
