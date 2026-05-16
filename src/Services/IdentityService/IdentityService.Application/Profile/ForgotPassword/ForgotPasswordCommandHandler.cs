using Bus.BuildingBlocks.Contracts.Events;
using IdentityService.Domain.Users;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using IdentityService.Application.Options;

namespace IdentityService.Application.Profile.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    UserManager<ApplicationUser> userManager,
    IPublishEndpoint publishEndpoint,
    IOptions<AppOptions> appOptions) : IRequestHandler<ForgotPasswordCommand>
{
    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || string.IsNullOrEmpty(user.Email))
            return;

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(System.Text.Encoding.UTF8.GetBytes(token));
        var baseUrl = appOptions.Value.FrontendBaseUrl.TrimEnd('/');
        var resetUrl =
            $"{baseUrl}/reset-password?email={Uri.EscapeDataString(user.Email)}&token={encodedToken}";

        await publishEndpoint.Publish(
            new PasswordResetRequestedIntegrationEvent(user.Email, resetUrl, DateTimeOffset.UtcNow),
            cancellationToken);
    }
}
