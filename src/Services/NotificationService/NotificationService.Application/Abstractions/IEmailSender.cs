namespace NotificationService.Application.Abstractions;

public interface IEmailSender
{
    Task SendAsync(string subject, string body, CancellationToken cancellationToken = default);

    Task SendToAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}
