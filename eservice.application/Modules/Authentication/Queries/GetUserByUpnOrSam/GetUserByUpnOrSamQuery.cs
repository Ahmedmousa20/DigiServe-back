using Core.Models.Login;
using MediatR;

namespace services.Modules.Authentication.Queries.GetUserByUpnOrSam;
public sealed record GetUserByUpnOrSamQuery(string upnOrSam) : IRequest<UserProfileModel>;
