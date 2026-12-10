using Core.Models.Auth;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Authentication.Commands.LoginViaNafath;

public sealed record LoginViaNafathCommand(LoginViaNafathModel Model) : IRequest<ApiResponse<AuthModel>>;

public sealed record LoginViaNafathModel(string? Token, string? TransactionId, int? LinkedAccountId);
