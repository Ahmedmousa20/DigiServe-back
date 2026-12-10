using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Governmentals.Commands.Register;

public sealed record RegisterGovernmentalCommand(WriteGovernmentalModel Model)
    : IRequest<ApiResponse<ReadGovernmentalModel>>;
