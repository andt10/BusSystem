using FluentValidation;
using IdentityService.Domain.Users;

namespace IdentityService.Application.Auth.RegisterUser;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    private static readonly HashSet<string> SelfServiceRoles =
    [
        RoleNames.User,
        RoleNames.Driver
    ];

    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.DisplayName).MaximumLength(200);
        RuleFor(x => x.Role).NotEmpty()
            .Must(r => SelfServiceRoles.Contains(r))
            .WithMessage($"Role must be {RoleNames.User} or {RoleNames.Driver}.");
    }
}
