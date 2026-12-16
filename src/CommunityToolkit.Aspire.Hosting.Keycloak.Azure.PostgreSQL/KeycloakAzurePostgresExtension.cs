using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Azure;

namespace Aspire.Hosting;

/// <summary>
/// Provides extension methods for connecting Keycloak to Azure Database for PostgreSQL.
/// </summary>
public static class KeycloakAzurePostgresExtension
{
    /// <summary>
    /// Configures Keycloak to use an Azure Database for PostgreSQL Flexible Server database,
    /// including when the server runs locally as a container.
    /// </summary>
    /// <param name="builder">The Keycloak resource builder.</param>
    /// <param name="database">The Azure PostgreSQL database to use.</param>
    /// <param name="username">The database username. Defaults to the server username.</param>
    /// <param name="password">The database password. Defaults to the server password.</param>
    /// <param name="xaEnabled">Whether to enable XA transactions.</param>
    /// <returns>The Keycloak resource builder.</returns>
    /// <exception cref="InvalidOperationException">Database credentials are unavailable for password authentication.</exception>
    [AspireExport("withAzurePostgres")]
    public static IResourceBuilder<KeycloakResource> WithPostgres(
        this IResourceBuilder<KeycloakResource> builder,
        IResourceBuilder<AzurePostgresFlexibleServerDatabaseResource> database,
        IResourceBuilder<ParameterResource>? username = null,
        IResourceBuilder<ParameterResource>? password = null,
        bool xaEnabled = false)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(database);

        var server = database.Resource.Parent;
        var user = username is null ? server.UserName : ReferenceExpression.Create($"{username.Resource}");
        var pass = password is null ? server.Password : ReferenceExpression.Create($"{password.Resource}");
        if (user is null || pass is null)
        {
            throw new InvalidOperationException(
                "Keycloak requires database credentials. Configure WithPasswordAuthentication() on the Azure PostgreSQL server or supply both username and password to WithPostgres().");
        }

        // Aspire's Azure JDBC URL includes the Entra authentication plugin even for password authentication.
        var jdbcUrl = server.IsContainer
            ? database.Resource.JdbcConnectionString
            : ReferenceExpression.Create($"jdbc:postgresql://{server.Host}:{server.Port}/{Uri.EscapeDataString(database.Resource.DatabaseName)}?sslmode=require");

        return KeycloakPostgresConfiguration.WithPostgresData(builder, database, jdbcUrl, user, pass, xaEnabled);
    }
}
