using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace NotificationService.API;

internal static class NotificationSqlBootstrap
{
    public static async Task EnsureDatabaseExistsAsync(string connectionString, CancellationToken cancellationToken = default)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        if (string.IsNullOrWhiteSpace(databaseName))
            return;

        if (!Regex.IsMatch(databaseName, @"^[A-Za-z][A-Za-z0-9_]*$"))
            throw new InvalidOperationException("NotificationDb connection string uses an unsupported database name.");

        builder.InitialCatalog = "master";

        await using var conn = new SqlConnection(builder.ConnectionString);
        await conn.OpenAsync(cancellationToken);

        var bracketed = "[" + databaseName.Replace("]", "]]") + "]";
        var sql =
            $"IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'{databaseName}') CREATE DATABASE {bracketed}";

        await using var cmd = new SqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
}
