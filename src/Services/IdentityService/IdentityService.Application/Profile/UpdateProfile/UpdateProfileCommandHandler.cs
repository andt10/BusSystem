using IdentityService.Application.Auth;
using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Profile.UpdateProfile;

public sealed class UpdateProfileCommandHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<UpdateProfileCommand, CommandResult>
{
    public async Task<CommandResult> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return CommandResult.Fail("User not found.");

        user.DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? null : request.DisplayName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();

        var update = await userManager.UpdateAsync(user);
        return update.Succeeded
            ? CommandResult.Ok()
            : CommandResult.Fail(update.Errors.Select(e => e.Description).ToArray());
    }
}
