using MimeKit;

namespace Services.Email;

public interface IEmailService
{
    Task<bool> Send(string to, string subject, string html, string? from = null, string? Cc = null);
    Task<bool> Send(string[] to, string subject, string html);
    Task<bool> Send(
        string[] to,
        string subject,
        MimeEntity html,
        string? from = null,
        string[]? Cc = null,
        MimePart? mimePart = null
    );
    Task<bool> Send(string to, string subject, MimeEntity html, string? from = null, string? Cc = null);
}
