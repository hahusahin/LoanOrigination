namespace LoanOrigination.Api.Configuration;

public static class ConfigurationExtensions
{
    /// <summary>
    /// Reads a connection string and refuses to continue without a usable value.
    /// Treats an empty entry as missing: appsettings.json carries the key with a blank
    /// value on purpose, so a null check alone would never fire.
    /// </summary>
    public static string GetRequiredConnectionString(this IConfiguration configuration, string name)
    {
        var value = configuration.GetConnectionString(name);

        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException(
                $"Connection string '{name}' is missing. Set it with: " +
                $"dotnet user-secrets set \"ConnectionStrings:{name}\" \"<value>\"")
            : value;
    }
}
