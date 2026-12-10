using core.Models.Auth;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Authentication.Commands.SendNafathCode;

public sealed record SendNafathCodeCommand(string NationalId) : IRequest<ApiResponse<NafathCredentialModel>>;
