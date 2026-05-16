using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Persistence;

public static class IdentityDbInitializer
{
    public static async Task EnsureSchemaAsync(IdentityDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        const string sql = """
            IF OBJECT_ID(N'[dbo].[RefreshTokens]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[RefreshTokens] (
                    [Id] uniqueidentifier NOT NULL,
                    [UserId] uniqueidentifier NOT NULL,
                    [TokenHash] nvarchar(128) NOT NULL,
                    [ExpiresAtUtc] datetime2 NOT NULL,
                    [CreatedAtUtc] datetime2 NOT NULL,
                    [RevokedAtUtc] datetime2 NULL,
                    [ReplacedByTokenHash] nvarchar(128) NULL,
                    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id])
                );
                CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [dbo].[RefreshTokens]([TokenHash]);
                CREATE INDEX [IX_RefreshTokens_UserId] ON [dbo].[RefreshTokens]([UserId]);
            END
            """;

        await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }
}
