namespace IdentityService.Application.Auth;

public sealed record CommandResult(bool Succeeded, IReadOnlyList<string> Errors)
{
    public static CommandResult Ok() => new(true, []);

    public static CommandResult Fail(params string[] errors) => new(false, errors);
}
