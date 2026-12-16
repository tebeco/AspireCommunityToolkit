using Aspire.Hosting.ApplicationModel;


namespace Aspire.Hosting;

/// <summary>
/// Provides extension methods for integrating Keycloak resources with PostgreSQL.
/// </summary>
public static class KeycloakPostgresExtension
{
    /// Adds support for Keycloak to connect to a specified Postgres database resource, with optional credentials
    /// and configuration for XA transactions.
    /// <param name="builder">
    /// The resource builder for configuring a Keycloak resource.
    /// </param>
    /// <param name="database">
    /// The resource builder for the Postgres database that Keycloak will connect to.
    /// </param>
    /// <param name="username">
    /// (Optional) The resource builder for the parameter defining the database username.
    /// If not provided, the parent database resource's username parameter will be used.
    /// </param>
    /// <param name="password">
    /// (Optional) The resource builder for the parameter defining the database password.
    /// If not provided, the parent database resource's password parameter will be used.
    /// </param>
    /// <param name="xaEnabled">
    /// A boolean flag indicating whether XA transactions are enabled. Defaults to false.
    /// </param>
    /// <returns>
    /// An updated resource builder with Postgres integration configured for the Keycloak resource.
    /// </returns>
    [AspireExport]
    public static IResourceBuilder<KeycloakResource> WithPostgres(
        this IResourceBuilder<KeycloakResource> builder,
        IResourceBuilder<PostgresDatabaseResource> database,
        IResourceBuilder<ParameterResource>? username = null,
        IResourceBuilder<ParameterResource>? password = null,
        bool xaEnabled = false)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(database);

        var server = database.Resource.Parent;

        var usernameReferenceExpression = username is null
            ? server.UserNameReference
            : ReferenceExpression.Create($"{username.Resource}");

        var passwordReferenceExpression = ReferenceExpression.Create($"{password?.Resource ?? server.PasswordParameter}");

        return KeycloakPostgresConfiguration.WithPostgresData(
            builder,
            database,
            database.Resource.JdbcConnectionString,
            usernameReferenceExpression,
            passwordReferenceExpression,
            xaEnabled);
    }
}
