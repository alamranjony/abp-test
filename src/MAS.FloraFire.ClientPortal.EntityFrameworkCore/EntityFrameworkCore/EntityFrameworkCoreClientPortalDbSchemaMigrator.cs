using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;

namespace MAS.FloraFire.ClientPortal.EntityFrameworkCore;

public class EntityFrameworkCoreClientPortalDbSchemaMigrator
    : IClientPortalDbSchemaMigrator,
        ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public EntityFrameworkCoreClientPortalDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _configuration = _serviceProvider.GetRequiredService<IConfiguration>();
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the ClientPortalDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider.GetRequiredService<ClientPortalDbContext>().Database.MigrateAsync();
    }

    /// <summary>
    /// Creates a new tenant database with the given tenant name and database name.
    /// </summary>
    /// <param name="tenantName">The name of the tenant for which the database is being created.</param>
    /// <param name="databaseName">The name of the new database to be created.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="Exception">Thrown when an error occurs during the database creation process.</exception>
    public async Task CreateTenantDatabaseAsync(string tenantName)
    {
        try
        {
            var prefix = _configuration
                .GetSection("Config:ClientPortal")
                .GetValue<string>("TenantDatabasePrefix");
            var dbName = $"{prefix}{tenantName}";
            var defaultConnectionString =
                _configuration.GetConnectionString("Default") ?? string.Empty;
            var elasticPoolName =
                _configuration["DatabaseSettings:ElasticPoolName"] ?? string.Empty;

            if (string.IsNullOrEmpty(defaultConnectionString))
                throw new ArgumentException("defaultConnectionString is required");

            // Create tenant database
            await CreateTenantDatabaseAsync(defaultConnectionString, dbName, elasticPoolName);

            // Apply migrations
            await _serviceProvider
                .GetRequiredService<ClientPortalDbContext>()
                .Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            // Handle database creation error
            Console.WriteLine($"Error creating database for tenant {tenantName}: {ex.Message}");
            throw; // Rethrow the exception for handling at a higher level
        }
    }

    private async Task CreateTenantDatabaseAsync(
        string connectionString,
        string tenantDatabaseName,
        string elasticPoolName
    )
    {
        if (string.IsNullOrEmpty(tenantDatabaseName))
            throw new ArgumentException(
                "tenantDatabaseName is required",
                nameof(tenantDatabaseName)
            );

        if (string.IsNullOrEmpty(connectionString))
            throw new ArgumentException("connectionString is required", nameof(tenantDatabaseName));

        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();

            bool isAzureSql = connection.DataSource.Contains("database.windows.net");
            string commandText;

            if (isAzureSql)
            {
                if (string.IsNullOrEmpty(elasticPoolName))
                    throw new ArgumentException(
                        "elasticPoolName is required for Azure SQL",
                        nameof(elasticPoolName)
                    );

                commandText =
                    $@"
                IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{tenantDatabaseName}')
                BEGIN
                    CREATE DATABASE [{tenantDatabaseName}] 
                    ( SERVICE_OBJECTIVE = ELASTIC_POOL ( name = {elasticPoolName} ) )
                END";
            }
            else
            {
                commandText =
                    $@"
                IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{tenantDatabaseName}')
                BEGIN
                    CREATE DATABASE [{tenantDatabaseName}]
                END";
            }

            using (var command = new SqlCommand(commandText, connection))
            {
                command.CommandTimeout = GetCommandTimeout();
                await command.ExecuteNonQueryAsync();
            }

            await connection.CloseAsync();
        }
    }

    public async Task RollbackDatabaseCreationAsync(string tenantName)
    {
        var connectionString = _configuration.GetConnectionString("Default") ?? string.Empty;

        if (string.IsNullOrEmpty(connectionString))
            throw new ArgumentException("connectionString is required");

        var prefix = _configuration
            .GetSection("Config:ClientPortal")
            .GetValue<string>("TenantDatabasePrefix");
        var dbName = $"{prefix}{tenantName}";

        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();

            string terminateConnectionsCommand =
                $@"
            IF EXISTS (SELECT * FROM sys.databases WHERE name = '{dbName}')
            BEGIN
                ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{dbName}];
            END";

            using (var command = new SqlCommand(terminateConnectionsCommand, connection))
            {
                command.CommandTimeout = GetCommandTimeout();
                await command.ExecuteNonQueryAsync();
            }

            await connection.CloseAsync();
        }
    }

    private int GetCommandTimeout()
    {
        const int defaultTimeout = 3000;
        var commandTimeoutString = _configuration["DatabaseSettings:CommandTimeoutInSeconds"];

        return int.TryParse(commandTimeoutString, out var timeout) ? timeout : defaultTimeout;
    }
}
