using System.Net;
using System.Net.Mail;

namespace Clinic.Infrastructure.Services;

public sealed class SmtpConfirmationEmailSender(IConfiguration configuration) : IConfirmationEmailSender
{
    public async Task SendAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        var section = configuration.GetSection("Email:Smtp");
        var host = section["Host"] ?? throw new InvalidOperationException("Email SMTP settings are missing.");
        var from = section["From"] ?? throw new InvalidOperationException("Email SMTP sender is missing.");
        var linkBase = configuration["Email:ConfirmationUrl"]
            ?? throw new InvalidOperationException("Email confirmation URL is missing.");
        var url = $"{linkBase}?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";

        using var message = new MailMessage(from, email, "Confirm your email",
            $"Please confirm your email address by opening this link: {url}");
        using var client = new SmtpClient(host, int.TryParse(section["Port"], out var port) ? port : 25)
        {
            EnableSsl = bool.TryParse(section["EnableSsl"], out var ssl) && ssl,
            Credentials = string.IsNullOrEmpty(section["Username"])
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(section["Username"], section["Password"])
        };
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }
}
