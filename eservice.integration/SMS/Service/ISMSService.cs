namespace eservice.integration.SMS.Service;

public interface ISMSService
{
    Task<bool> SendAsync(string phone, string content, CancellationToken cancellationToken = default);
}
