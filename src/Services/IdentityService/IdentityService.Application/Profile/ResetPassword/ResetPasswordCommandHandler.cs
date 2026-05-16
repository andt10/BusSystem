using System.Text;
using IdentityService.Application.Auth;
using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace IdentityService.Application.Profile.ResetPassword;

public sealed class ResetPasswordCommandHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<ResetPasswordCommand, CommandResult>
{
    public async Task<CommandResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return CommandResult.Fail("Invalid email or reset token.");

        string identityToken;
        try
        {
            var bytes = WebEncoders.Base64UrlDecode(request.Token);
            identityToken = Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return CommandResult.Fail("Invalid email or reset token.");
        }

        var result = await userManager.ResetPasswordAsync(user, identityToken, request.NewPassword);
        return result.Succeeded
            ? CommandResult.Ok()
            : CommandResult.Fail(result.Errors.Select(e => e.Description).ToArray());
    }
}
