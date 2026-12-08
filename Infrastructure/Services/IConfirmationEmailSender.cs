namespace Clinic.Infrastructure.Services;

public interface IConfirmationEmailSender
{
    Task SendAsync(string email, string token, CancellationToken cancellationToken = default);
}
