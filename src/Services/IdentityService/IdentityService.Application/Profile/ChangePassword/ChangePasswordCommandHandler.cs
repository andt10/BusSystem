using IdentityService.Application.Auth;
using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Profile.ChangePassword;

public sealed class ChangePasswordCommandHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<ChangePasswordCommand, CommandResult>
{
    public async Task<CommandResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return CommandResult.Fail("User not found.");

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        return result.Succeeded
            ? CommandResult.Ok()
            : CommandResult.Fail(result.Errors.Select(e => e.Description).ToArray());
    }
}
