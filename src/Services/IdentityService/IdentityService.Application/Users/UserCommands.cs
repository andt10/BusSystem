using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Users;

public sealed record UserDto(Guid Id, string Email, string? DisplayName, IReadOnlyList<string> Roles);

public sealed record ListUsersQuery : IRequest<IReadOnlyList<UserDto>>;
public sealed record GetUserQuery(Guid Id) : IRequest<UserDto?>;
public sealed record UpdateUserCommand(Guid Id, string? DisplayName, string Role) : IRequest<bool>;
public sealed record DeleteUserCommand(Guid Id) : IRequest<bool>;

public sealed class UserCommandHandlers(UserManager<ApplicationUser> userManager)
    : IRequestHandler<ListUsersQuery, IReadOnlyList<UserDto>>,
        IRequestHandler<GetUserQuery, UserDto?>,
        IRequestHandler<UpdateUserCommand, bool>,
        IRequestHandler<DeleteUserCommand, bool>
{
    public async Task<IReadOnlyList<UserDto>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        var users = userManager.Users.OrderBy(u => u.Email).ToList();
        var result = new List<UserDto>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new UserDto(user.Id, user.Email ?? string.Empty, user.DisplayName, roles.ToList()));
        }

        return result;
    }

    public async Task<UserDto?> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
            return null;

        var roles = await userManager.GetRolesAsync(user);
        return new UserDto(user.Id, user.Email ?? string.Empty, user.DisplayName, roles.ToList());
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
            return false;

        if (!RoleNames.All.Contains(request.Role))
            return false;

        user.DisplayName = request.DisplayName;
        var update = await userManager.UpdateAsync(user);
        if (!update.Succeeded)
            return false;

        var currentRoles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, currentRoles);
        await userManager.AddToRoleAsync(user, request.Role);
        return true;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
            return false;

        var result = await userManager.DeleteAsync(user);
        return result.Succeeded;
    }
}
