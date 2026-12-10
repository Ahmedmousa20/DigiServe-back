using System.Security.Claims;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using MimeKit.Text;
using Services.Logging;

namespace Services.Email;

public class StagingEmailService : IStagingEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<StagingEmailService> _logger;
    private readonly IExceptionLoggingService _exceptionLoggingService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    // TEMPORARY (testing only): every outgoing message is redirected to these mailboxes instead
    // of its real recipients. Remove this list and the redirect block in SendMessageAsync to
    // restore normal routing before going live.

    public StagingEmailService(
        IConfiguration config,
        ILogger<StagingEmailService> logger,
        IExceptionLoggingService exceptionLoggingService,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _config = config;
        _logger = logger;
        _exceptionLoggingService = exceptionLoggingService;
        _httpContextAccessor = httpContextAccessor;
    }

    #region PUBLIC METHODS

    // 1 - SINGLE RECIPIENT, HTML BODY
    public Task<bool> Send(string to, string subject, string html, string? from = null, string? Cc = null)
    {
        return Send(to, subject, BuildHtmlBody(html), from, Cc);
    }

    // 2 - MULTIPLE RECIPIENTS, HTML BODY
    public Task<bool> Send(string[] to, string subject, string html)
    {
        return Send(to, subject, BuildHtmlBody(html));
    }

    // 3 - MULTIPLE RECIPIENTS, MIME BODY (+ CC AND OPTIONAL ATTACHMENT)
    public Task<bool> Send(
        string[] to,
        string subject,
        MimeEntity html,
        string? from = null,
        string[]? Cc = null,
        MimePart? mimePart = null
    )
    {
        MimeEntity body = html;

        if (mimePart != null)
        {
            var multipart = new Multipart("mixed") { html, mimePart };
            body = multipart;
        }

        return SendMessageAsync(to, subject, body, from, Cc);
    }

    // 4 - SINGLE RECIPIENT, MIME BODY
    public Task<bool> Send(string to, string subject, MimeEntity html, string? from = null, string? Cc = null)
    {
        return SendMessageAsync(new[] { to }, subject, html, from, Cc is null ? null : new[] { Cc });
    }

    #endregion

    #region SMTP CORE

    private static MimeEntity BuildHtmlBody(string html) => new TextPart(TextFormat.Html) { Text = html };

    private async Task<bool> SendMessageAsync(
        IEnumerable<string> to,
        string subject,
        MimeEntity body,
        string? from,
        IEnumerable<string>? cc
    )
    {
        SmtpClient? smtp = null;

        try
        {
            var sender = from ?? _config["Email:From"];

            if (string.IsNullOrWhiteSpace(sender))
                throw new InvalidOperationException("Missing configuration value 'Email:From'.");

            // materialized once: "to" is only an IEnumerable and is inspected twice below
            var recipients = to as IReadOnlyCollection<string> ?? to.ToList();

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(sender));
            AddAddresses(email.To, recipients);
            AddAddresses(email.Cc, cc);

            email.Subject = subject;
            email.Body = body;

            // the guard runs against the real recipients, before the test redirect, so a message
            // with no valid recipient still fails the way it would with normal routing
            if (email.To.Count == 0 && email.Cc.Count == 0)
            {
                _logger.LogWarning("Email '{Subject}' was not sent because it has no valid recipient.", subject);
                return false;
            }

            var host = _config["Email:Host"];
            var user = _config["Email:smtpEmail"] ?? sender;
            var password = _config["Email:smtpPassword"];

            if (string.IsNullOrWhiteSpace(host))
                throw new InvalidOperationException("Missing configuration value 'Email:Host'.");

            if (!int.TryParse(_config["Email:Port"], out var port))
                throw new InvalidOperationException("Missing or invalid configuration value 'Email:Port'.");

            smtp = new SmtpClient();
            await smtp.ConnectAsync(host, port, SecureSocketOptions.Auto);

            if (!string.IsNullOrWhiteSpace(password))
                await smtp.AuthenticateAsync(user, password);

            // MailKit returns the SMTP server's final response, e.g. Gmail's "2.0.0 OK <queue-id>".
            // It is the only proof of what the server actually accepted, so log it.
            var serverResponse = await smtp.SendAsync(email);

            _logger.LogInformation(
                "Email '{Subject}' accepted by {Host} for To=[{To}] Cc=[{Cc}]. Server response: {Response}",
                subject,
                host,
                string.Join(", ", email.To.Mailboxes.Select(m => m.Address)),
                string.Join(", ", email.Cc.Mailboxes.Select(m => m.Address)),
                serverResponse
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email '{Subject}'.", subject);
            await LogExceptionAsync(ex);
            return false;
        }
        finally
        {
            if (smtp != null)
            {
                if (smtp.IsConnected)
                {
                    try
                    {
                        await smtp.DisconnectAsync(true);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to disconnect cleanly from the SMTP server.");
                    }
                }

                smtp.Dispose();
            }
        }
    }

    /// <summary>
    /// TEMPORARY (testing only): replaces the real recipients with <see cref="TestRedirectAddresses"/>
    /// and records the originals in X-Original-* headers so the intended audience stays visible.
    /// </summary>
    //private void RedirectToTestMailbox(MimeMessage email)
    //{
    //    var originalTo = string.Join(", ", email.To.Mailboxes.Select(m => m.Address));
    //    var originalCc = string.Join(", ", email.Cc.Mailboxes.Select(m => m.Address));

    //    email.To.Clear();
    //    email.Cc.Clear();
    //    email.Bcc.Clear();
    //    AddAddresses(email.To, TestRedirectAddresses);

    //    if (originalTo.Length > 0)
    //        email.Headers.Add("X-Original-To", originalTo);

    //    if (originalCc.Length > 0)
    //        email.Headers.Add("X-Original-Cc", originalCc);

    //    _logger.LogWarning(
    //        "TEST REDIRECT: email '{Subject}' intended for To=[{OriginalTo}] Cc=[{OriginalCc}] is being sent to [{RedirectAddresses}] instead.",
    //        email.Subject,
    //        originalTo,
    //        originalCc,
    //        string.Join(", ", TestRedirectAddresses)
    //    );
    //}

    private static void AddAddresses(InternetAddressList list, IEnumerable<string>? addresses)
    {
        if (addresses == null)
            return;

        foreach (var address in addresses)
        {
            if (string.IsNullOrWhiteSpace(address))
                continue;

            if (MailboxAddress.TryParse(address, out var parsed) && parsed != null)
                list.Add(parsed);
        }
    }

    private async Task LogExceptionAsync(Exception ex)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var requestPath = httpContext?.Request?.Path.Value;
            var userId = httpContext?.User?.FindFirstValue("uid");

            await _exceptionLoggingService.LogExceptionAsync(ex, requestPath, userId);
        }
        catch (Exception loggingException)
        {
            // never let a logging failure break the calling flow
            _logger.LogError(loggingException, "Failed to persist the email exception log.");
        }
    }

    #endregion
}
