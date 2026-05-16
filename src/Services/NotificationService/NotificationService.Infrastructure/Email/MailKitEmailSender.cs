using MailKit.Net.Smtp;
using MimeKit;
using NotificationService.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace NotificationService.Infrastructure.Email;

public sealed class MailKitEmailSender(IOptions<SmtpOptions> options, ILogger<MailKitEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string subject, string body, CancellationToken cancellationToken = default) =>
        SendToAsync(options.Value.To, subject, body, cancellationToken);

    public async Task SendToAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        var opt = options.Value;
        if (string.IsNullOrWhiteSpace(opt.Host))
        {
            logger.LogInformation(
                "SMTP not configured. Skipping email. To={To} Subject={Subject}",
                toEmail,
                subject);
            return;
        }

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(opt.From));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(opt.Host, opt.Port, MailKit.Security.SecureSocketOptions.StartTls, cancellationToken);
        if (!string.IsNullOrEmpty(opt.User))
            await client.AuthenticateAsync(opt.User, opt.Password, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
