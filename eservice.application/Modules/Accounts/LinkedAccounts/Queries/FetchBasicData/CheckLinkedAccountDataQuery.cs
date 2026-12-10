using Core.Models.Login;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.FetchBasicData;

public sealed record CheckLinkedAccountDataQuery(string UnionNumber) : IRequest<UserProfileModel>;
