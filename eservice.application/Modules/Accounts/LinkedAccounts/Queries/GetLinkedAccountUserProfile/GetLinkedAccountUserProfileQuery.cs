using core.Models.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountUserProfile;

public record GetLinkedAccountUserProfileQuery(int LinkedAccountUserProfileId) : IRequest<LinkedAcccountUserProfile> { }
