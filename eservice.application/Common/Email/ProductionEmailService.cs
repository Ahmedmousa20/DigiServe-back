using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using Services.Logging;

namespace Services.Email;

public class ProductionEmailService : IProductionEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<ProductionEmailService> _logger;
    private readonly IExceptionLoggingService _exceptionLoggingService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IHttpClientFactory _httpClientFactory;

    public ProductionEmailService(
        IConfiguration config,
        ILogger<ProductionEmailService> logger,
        IExceptionLoggingService exceptionLoggingService,
        IHttpContextAccessor httpContextAccessor,
        IHttpClientFactory httpClientFactory
    )
    {
        _config = config;
        _logger = logger;
        _exceptionLoggingService = exceptionLoggingService;
        _httpContextAccessor = httpContextAccessor;
        _httpClientFactory = httpClientFactory;
    }

    #region LOGGING

    private async Task Log(Exception ex)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var requestPath = httpContext?.Request?.Path.Value;
            var userId = httpContext?.User?.FindFirstValue("uid");

            await _exceptionLoggingService.LogExceptionAsync(ex, requestPath, userId);
        }
        catch
        {
            // avoid logging failures breaking flow
        }
    }

    #endregion

    #region API GATEWAY CORE

    private async Task<bool> SendViaGatewayAsync(string to, string subject, string html)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();

            var payload = new
            {
                EmailTo = to,
                EmailSubject = subject,
                EmailBody = html,
                IsHtml = true,
            };

            var response = await client.PostAsync(
                "https://extcrm.scega.gov.sa/SMSGateway/api/EmailManger/SendDeemEmail",
                new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            );

            var body = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return true;

            await Log(new Exception($"Email Gateway failed: {response.StatusCode} - {body}"));
            return false;
        }
        catch (Exception ex)
        {
            await Log(ex);
            return false;
        }
    }

    #endregion

    #region HELPERS

    private static string ExtractHtml(MimeEntity body)
    {
        return body switch
        {
            TextPart textPart => textPart.Text,
            Multipart multipart => multipart.ToString(),
            _ => body.ToString(),
        };
    }

    #endregion

    #region PUBLIC METHODS

    // 1 - SINGLE EMAIL
    public async Task<bool> Send(string to, string subject, string html, string? from = null, string cc = null)
    {
        return await SendViaGatewayAsync(to, subject, html);
    }

    // 2 - MULTIPLE EMAILS
    public async Task<bool> Send(string[] to, string subject, string html)
    {
        var tasks = to.Select(receiver => SendViaGatewayAsync(receiver, subject, html));

        var results = await Task.WhenAll(tasks);

        return results.All(x => x);
    }

    // 3 - ADVANCED EMAIL (CC + ATTACHMENT SUPPORT AS HTML ONLY)
    public async Task<bool> Send(
        string[] to,
        string subject,
        MimeEntity body,
        string? from = null,
        string[] cc = null,
        MimePart mimePart = null
    )
    {
        var html = ExtractHtml(body);

        var recipients = new List<string>(to);

        if (cc?.Length > 0)
            recipients.AddRange(cc);

        var tasks = recipients.Distinct().Select(receiver => SendViaGatewayAsync(receiver, subject, html));

        var results = await Task.WhenAll(tasks);

        return results.All(x => x);
    }

    // 4 - SINGLE MIME EMAIL
    public async Task<bool> Send(string to, string subject, MimeEntity body, string? from = null, string cc = null)
    {
        var html = ExtractHtml(body);

        return await SendViaGatewayAsync(to, subject, html);
    }

    // 5 - DIRECT GATEWAY USAGE
    public async Task<bool> SendViaGateway(string to, string subject, string html)
    {
        return await SendViaGatewayAsync(to, subject, html);
    }

    #endregion
}
