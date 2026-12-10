using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

public static class PasswordMailer
{
    // Generates a secure random password (no ambiguous chars by default)
    public static string GenerateRandomPassword(int length = 12)
    {
        if (length < 8) throw new ArgumentOutOfRangeException(nameof(length), "Min length is 8.");

        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%^&*-_";
        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);

        var result = new char[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = chars[bytes[i] % chars.Length];
        }

        return new string(result);
    }

    public static async Task<string> GenerateAndSendPasswordAsync(
        string toEmail,
        string smtpHost,
        int smtpPort,
        string smtpUser,
        string smtpPass,
        bool enableSsl = true)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
            throw new ArgumentException("Email is required.", nameof(toEmail));

        // Simple email format check
        if (!Regex.IsMatch(toEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Invalid email format.", nameof(toEmail));

        var newPassword = GenerateRandomPassword(12);

        using var message = new MailMessage
        {
            From = new MailAddress(smtpUser, "Support"),
            Subject = "Your new temporary password",
            Body =
$@"Hello,

Your temporary password is: {newPassword}

Please log in and change it immediately.

Thanks.",
            IsBodyHtml = false
        };

        message.To.Add(toEmail);

        using var client = new SmtpClient(smtpHost, smtpPort)
        {
            Credentials = new NetworkCredential(smtpUser, smtpPass),
            EnableSsl = enableSsl
        };

        await client.SendMailAsync(message);

        // Return it if you need to store/hash it in DB (recommended: hash + force change)
        return newPassword;
    }
}
