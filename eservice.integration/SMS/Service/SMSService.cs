using System.Net.Http.Json;
using eservice.integration.SMS.Configuration;
using eservice.integration.SMS.Models;
using Microsoft.Extensions.Options;
using static core.Enum.Enum;

namespace eservice.integration.SMS.Service;

public class SMSService(IHttpClientFactory httpClientFactory, IOptions<SMSConfiguration> smsConfiguration)
    : ISMSService
{
    public async Task<bool> SendAsync(string phone, string content, CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = httpClientFactory.CreateClient(nameof(IntegrationHttpClient.SMS));
            var responseMessage = await client.PostAsJsonAsync(
                new Uri(smsConfiguration.Value.Endpoint),
                new SendSMSModel { MobileNumber = phone, MessageBody = content },
                cancellationToken
            );
            responseMessage.EnsureSuccessStatusCode();
            var response = await responseMessage.Content.ReadFromJsonAsync<SendSMSResponseModel>(cancellationToken);
            return response.IsSuccessful;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
