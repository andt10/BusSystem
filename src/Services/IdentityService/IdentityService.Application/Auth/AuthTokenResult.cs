namespace IdentityService.Application.Auth;

public sealed record AuthTokenResult(
    string AccessToken,
    int ExpiresInSeconds,
    string TokenType,
    string? RefreshToken = null,
    int? RefreshExpiresInSeconds = null);

public sealed record AuthOperationResponse(bool Succeeded, AuthTokenResult? Token, IReadOnlyList<string> Errors)
{
    public static AuthOperationResponse Ok(AuthTokenResult token) =>
        new(true, token, Array.Empty<string>());

    public static AuthOperationResponse Fail(params string[] errors) =>
        new(false, null, errors);
}
