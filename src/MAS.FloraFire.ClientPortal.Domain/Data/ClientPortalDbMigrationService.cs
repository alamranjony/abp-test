using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.Data;

public class ClientPortalDbMigrationService : ITransientDependency
{
    public ILogger<ClientPortalDbMigrationService> Logger { get; set; }

    private readonly IConfiguration _configuration;
    private readonly IDataSeeder _dataSeeder;
    private readonly IEnumerable<IClientPortalDbSchemaMigrator> _dbSchemaMigrators;
    private readonly ITenantRepository _tenantRepository;
    private readonly ICurrentTenant _currentTenant;

    public ClientPortalDbMigrationService(
        IConfiguration configuration,
        IDataSeeder dataSeeder,
        ITenantRepository tenantRepository,
        ICurrentTenant currentTenant,
        IEnumerable<IClientPortalDbSchemaMigrator> dbSchemaMigrators
    )
    {
        _configuration = configuration;
        _dataSeeder = dataSeeder;
        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _dbSchemaMigrators = dbSchemaMigrators;

        Logger = NullLogger<ClientPortalDbMigrationService>.Instance;
    }

    public async Task MigrateAsync()
    {
        var initialMigrationAdded = AddInitialMigrationIfNotExist();

        if (initialMigrationAdded)
        {
            return;
        }

        Logger.LogInformation("Started database migrations...");

        await MigrateDatabaseSchemaAsync();
        await SeedDataAsync();

        Logger.LogInformation($"Successfully completed host database migrations.");

        var tenants = await _tenantRepository.GetListAsync(includeDetails: true);

        var migratedDatabaseSchemas = new HashSet<string>();
        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                if (tenant.ConnectionStrings.Any())
                {
                    var tenantConnectionStrings = tenant
                        .ConnectionStrings.Select(x => x.Value)
                        .ToList();

                    if (!migratedDatabaseSchemas.IsSupersetOf(tenantConnectionStrings))
                    {
                        await MigrateDatabaseSchemaAsync(tenant);

                        migratedDatabaseSchemas.AddIfNotContains(tenantConnectionStrings);
                    }
                }

                await SeedDataAsync(tenant);
            }

            Logger.LogInformation(
                $"Successfully completed {tenant.Name} tenant database migrations."
            );
        }

        Logger.LogInformation("Successfully completed all database migrations.");
        Logger.LogInformation("You can safely end this process...");
    }

    public async Task MigrateTenantAsync(Tenant tenant)
    {
        if (tenant.ConnectionStrings.Any())
        {
            foreach (var migrator in _dbSchemaMigrators)
            {
                await migrator.CreateTenantDatabaseAsync(tenant.Name);
            }

            Logger.LogInformation(
                $"Successfully completed {tenant.Name} tenant database migrations."
            );
        }
    }

    public async Task RollbackDatabaseCreationAsync(Tenant tenant)
    {
        if (tenant.ConnectionStrings.Any())
        {
            foreach (var migrator in _dbSchemaMigrators)
            {
                await migrator.RollbackDatabaseCreationAsync(tenant.Name);
            }
        }
    }

    public string PrepareTenantConnectionString(Tenant tenant)
    {
        if (!tenant.ConnectionStrings.Any())
        {
            var prefix = _configuration
                .GetSection("Config:ClientPortal")
                .GetValue<string>("TenantDatabasePrefix");
            var dbName = $"{prefix}{tenant.Name}";
            var defaultConnectionString =
                _configuration.GetConnectionString("Default") ?? string.Empty;
            if (string.IsNullOrEmpty(defaultConnectionString))
                throw new ArgumentException("defaultConnectionString is required");

            return ReplaceDatabaseName(defaultConnectionString, dbName);
        }
        else
        {
            return tenant.FindDefaultConnectionString();
        }
    }

    private string ReplaceDatabaseName(string connectionString, string newDatabaseName)
    {
        // Split the connection string by the 'Database=' part
        string[] parts = connectionString.Split(
            new string[] { "Database=" },
            StringSplitOptions.None
        );

        // Further split the remaining part by the first semicolon to isolate the database name
        string[] rest = parts[1].Split(new char[] { ';' }, 2);

        // Construct the new connection string with the new database name
        string newConnectionString = parts[0] + "Database=" + newDatabaseName + ";" + rest[1];

        return newConnectionString;
    }

    private async Task MigrateDatabaseSchemaAsync(Tenant? tenant = null)
    {
        Logger.LogInformation(
            $"Migrating schema for {(tenant == null ? "host" : tenant.Name + " tenant")} database..."
        );

        foreach (var migrator in _dbSchemaMigrators)
        {
            await migrator.MigrateAsync();
        }
    }

    private async Task SeedDataAsync(Tenant? tenant = null)
    {
        Logger.LogInformation(
            $"Executing {(tenant == null ? "host" : tenant.Name + " tenant")} database seed..."
        );

        await _dataSeeder.SeedAsync(
            new DataSeedContext(tenant?.Id)
                .WithProperty(
                    IdentityDataSeedContributor.AdminEmailPropertyName,
                    ClientPortalConsts.AdminEmailDefaultValue
                )
                .WithProperty(
                    IdentityDataSeedContributor.AdminPasswordPropertyName,
                    ClientPortalConsts.AdminPasswordDefaultValue
                )
        );
    }

    private bool AddInitialMigrationIfNotExist()
    {
        try
        {
            if (!DbMigrationsProjectExists())
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }

        try
        {
            if (!MigrationsFolderExists())
            {
                AddInitialMigration();
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception e)
        {
            Logger.LogWarning("Couldn't determinate if any migrations exist : " + e.Message);
            return false;
        }
    }

    private bool DbMigrationsProjectExists()
    {
        var dbMigrationsProjectFolder = GetEntityFrameworkCoreProjectFolderPath();

        return dbMigrationsProjectFolder != null;
    }

    private bool MigrationsFolderExists()
    {
        var dbMigrationsProjectFolder = GetEntityFrameworkCoreProjectFolderPath();

        return dbMigrationsProjectFolder != null
            && Directory.Exists(Path.Combine(dbMigrationsProjectFolder, "Migrations"));
    }

    private void AddInitialMigration()
    {
        Logger.LogInformation("Creating initial migration...");

        string argumentPrefix;
        string fileName;

        if (
            RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
            || RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
        )
        {
            argumentPrefix = "-c";
            fileName = "/bin/bash";
        }
        else
        {
            argumentPrefix = "/C";
            fileName = "cmd.exe";
        }

        var procStartInfo = new ProcessStartInfo(
            fileName,
            $"{argumentPrefix} \"abp create-migration-and-run-migrator \"{GetEntityFrameworkCoreProjectFolderPath()}\"\""
        );

        try
        {
            Process.Start(procStartInfo);
        }
        catch (Exception)
        {
            throw new Exception("Couldn't run ABP CLI...");
        }
    }

    private string? GetEntityFrameworkCoreProjectFolderPath()
    {
        var slnDirectoryPath = GetSolutionDirectoryPath();

        if (slnDirectoryPath == null)
        {
            throw new Exception("Solution folder not found!");
        }

        var srcDirectoryPath = Path.Combine(slnDirectoryPath, "src");

        return Directory
            .GetDirectories(srcDirectoryPath)
            .FirstOrDefault(d => d.EndsWith(".EntityFrameworkCore"));
    }

    private string? GetSolutionDirectoryPath()
    {
        var currentDirectory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (currentDirectory != null && Directory.GetParent(currentDirectory.FullName) != null)
        {
            currentDirectory = Directory.GetParent(currentDirectory.FullName);

            if (
                currentDirectory != null
                && Directory
                    .GetFiles(currentDirectory.FullName)
                    .FirstOrDefault(f => f.EndsWith(".sln")) != null
            )
            {
                return currentDirectory.FullName;
            }
        }

        return null;
    }
}
