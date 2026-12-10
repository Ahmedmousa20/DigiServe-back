using Core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Queries.GetUserByAdSid;

public sealed record GetUserByAdSidQuery(string AdSid) : IRequest<UserProfileModel>;
