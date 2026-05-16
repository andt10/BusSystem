using IdentityService.Application.Auth;
using IdentityService.Application.Auth.LoginUser;
using FluentValidation.TestHelper;

namespace IdentityService.Application.Tests;

public sealed class LoginUserCommandValidatorTests
{
    [Fact]
    public void Empty_email_fails_validation()
    {
        var validator = new LoginUserCommandValidator();
        var result = validator.TestValidate(new LoginUserCommand("", "Password1!"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
