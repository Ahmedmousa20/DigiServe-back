using eservice.integration.Nafath.Models;

namespace eservice.integration.Nafath.Servcie;

public interface INafathService
{
    Task<ResponseNafathSpRequestModel> SendCodeAsync(string nationalId, CancellationToken cancellationToken = default);
}
