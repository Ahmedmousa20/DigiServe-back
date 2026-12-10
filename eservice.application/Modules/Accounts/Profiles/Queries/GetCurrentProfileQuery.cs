using core.Models.Accounts.Profiles;
using MediatR;

namespace services.Modules.Accounts.Profiles.Queries;

public sealed record GetCurrentProfileQuery(int? Id) : IRequest<ProfileData>;
