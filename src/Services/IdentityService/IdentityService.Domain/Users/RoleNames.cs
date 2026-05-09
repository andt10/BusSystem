namespace IdentityService.Domain.Users;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string User = "User";
    public const string Driver = "Driver";

    public static readonly IReadOnlyList<string> All = [Admin, User, Driver];
}
