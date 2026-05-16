using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;

namespace NotificationService.Infrastructure.Consumers;

public sealed class PasswordResetRequestedConsumer(
    IEmailSender email,
    ILogger<PasswordResetRequestedConsumer> logger) : IConsumer<PasswordResetRequestedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<PasswordResetRequestedIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("Password reset requested for {Email}", m.Email);
        await email.SendToAsync(
            m.Email,
            "Đặt lại mật khẩu BusSystem",
            $"Bạn đã yêu cầu đặt lại mật khẩu. Mở liên kết sau (có hiệu lực trong thời gian giới hạn):\n\n{m.ResetUrl}",
            context.CancellationToken);
    }
}
