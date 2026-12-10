using Core.Models.Auth;

namespace services.Hubs.NafathAuth;

public interface INafathAuthHub
{
    Task FetchCredential(AuthModel authModel);
    Task NafathLoginSuccessfullyAndNeedFetchCredential();
}
