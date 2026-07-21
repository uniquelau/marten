#nullable enable
using JasperFx;
using Npgsql;

namespace Marten.Schema;

public interface IDatabaseCreationExpressions
{
    /// <param name="tenantId">If omitted, configure for default tenancy</param>
    ITenantDatabaseCreationExpressions ForTenant(string tenantId = StorageConstants.DefaultTenantId);

    /// <summary>
    ///     Setup the maintenance database to which to connect to prior to database creation.
    ///     If not specified, the store connection string with 'postgres' as database is used.
    /// </summary>
    IDatabaseCreationExpressions MaintenanceDatabase(string maintenanceDbConnectionString);

    /// <summary>
    ///     Setup the maintenance database to which to connect to prior to database creation through
    ///     a supplied NpgsqlDataSource. Use this option when the maintenance connection requires
    ///     authentication that a static connection string cannot express, e.g. rotating access tokens
    ///     with Azure Entra managed identities. The data source should target the maintenance database
    ///     (usually 'postgres'), not the application database, and its lifecycle is controlled by the caller.
    ///     Marten will not dispose the supplied data source.
    /// </summary>
    IDatabaseCreationExpressions MaintenanceDatabase(NpgsqlDataSource maintenanceDataSource);
}
