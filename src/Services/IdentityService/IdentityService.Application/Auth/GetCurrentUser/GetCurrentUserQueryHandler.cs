using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Auth.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(UserManager<ApplicationUser> userManager)
    : IRequestHandler<GetCurrentUserQuery, CurrentUserDto?>
{
    public async Task<CurrentUserDto?> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return null;

        var roles = await userManager.GetRolesAsync(user);
        return new CurrentUserDto(user.Id, user.Email ?? "", user.DisplayName, user.PhoneNumber, roles.ToArray());
    }
}
