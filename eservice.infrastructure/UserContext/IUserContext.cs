namespace infra.UserContext;

public interface IUserContext
{
    (bool Exist, string Value) RemoteIp { get; }
    (bool Exist, string Value) UserId { get; }
    (bool Exist, int Value) ProfileId { get; }
    (bool Exist, IEnumerable<string> Value) RoleIds { get; }
    (bool Exist, IEnumerable<string> Value) RoleNames { get; }
    (bool Exist, string Value) ApplicationType { get; }
    (bool, string Value) AccessToken { get; }
    (bool, string Value) RefreshToken { get; }
    (bool, string Value) RefreshJti { get; }
    (bool, int Value) LinkedAccountId { get; }
    (bool, int? Value) CompanyId { get; }
    bool IsAuthenticated();
    bool IsHttpRequest();
}
