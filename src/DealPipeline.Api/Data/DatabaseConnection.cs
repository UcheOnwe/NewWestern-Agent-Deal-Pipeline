using Npgsql;

namespace DealPipeline.Api.Data;

/// <summary>
/// Accepts the two forms hosts hand out: Npgsql "Host=...;Database=..." and postgresql:// URIs.
/// Errors never include the configured value, because it holds the password and startup errors are logged.
/// </summary>
public static class DatabaseConnection
{
    private const string Invalid =
        "ConnectionStrings__Default is not usable. Provide a postgresql://user:password@host/database URI " +
        "or \"Host=...;Database=...;Username=...;Password=...;SSL Mode=Require\".";

    public static string Normalize(string? configured)
    {
        var value = configured?.Trim().Trim('"', '\'');
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Set the ConnectionStrings__Default environment variable.");

        NpgsqlConnectionStringBuilder builder;
        try
        {
            builder = value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
                    ? FromUri(new Uri(value))
                    : new NpgsqlConnectionStringBuilder(value);
        }
        catch (Exception e) when (e is ArgumentException or FormatException)
        {
            throw new InvalidOperationException(Invalid); // no inner exception: it can quote the password
        }

        if (string.IsNullOrEmpty(builder.Host))
            throw new InvalidOperationException(Invalid);

        // Password authentication only. Turning GSS off avoids a missing Kerberos library error in the container.
        builder.GssEncryptionMode = GssEncryptionMode.Disable;
        return builder.ConnectionString;
    }

    private static NpgsqlConnectionStringBuilder FromUri(Uri uri)
    {
        var credentials = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credentials[0]),
        };
        if (credentials.Length == 2)
            builder.Password = Uri.UnescapeDataString(credentials[1]);

        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length != 2) continue;
            var setting = parts[1].Replace("-", ""); // libpq "verify-full" is Npgsql "VerifyFull"
            if (parts[0] == "sslmode")
                builder.SslMode = Enum.Parse<SslMode>(setting, ignoreCase: true);
            else if (parts[0] == "channel_binding")
                builder.ChannelBinding = Enum.Parse<ChannelBinding>(setting, ignoreCase: true);
        }
        return builder;
    }
}
