using Core.Models.Auth;
using MediatR;

namespace services.Modules.Authentication.Queries.GetCurrentUserData;

/// <summary>
/// Display data of the signed-in user, or <c>null</c> when the request is anonymous.
/// </summary>
public sealed record GetCurrentUserDataQuery : IRequest<UserDataModel?>;
