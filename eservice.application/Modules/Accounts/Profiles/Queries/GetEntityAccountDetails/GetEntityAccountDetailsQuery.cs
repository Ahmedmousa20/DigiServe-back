using core.Models.Accounts.Profiles;
using MediatR;

namespace services.Modules.Accounts.Profiles.Queries.GetEntityAccountDetails;

public sealed record GetEntityAccountDetailsQuery(int linkedAccountId) : IRequest<ProfileData>;
