using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.EntityFrameworkCore;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using Microsoft.Extensions.Localization;
using Quartz;
using Serilog;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal;

public class DatabaseHealthCheckJob : QuartzBackgroundWorkerBase
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IDbContextProvider<ClientPortalDbContext> _dbContextProvider;
    private readonly ILogger _logger;
    private readonly IUnitOfWorkManager _uowManager;
    private readonly IErrorLogMailSender _errorLogMailSender;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    private const int BatchSize = 20;
    private const int MaxDegreeOfParallelism = 5;
    private const int MaxRetries = 2;
    private const int ConnectionTimeoutInSecond = 30;

    public DatabaseHealthCheckJob(
        ITenantRepository tenantRepository,
        ICurrentTenant currentTenant,
        IDbContextProvider<ClientPortalDbContext> dbContextProvider,
        ILogger logger,
        IUnitOfWorkManager uowManager,
        IErrorLogMailSender errorLogMailSender,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _dbContextProvider = dbContextProvider;
        _logger = logger;
        _uowManager = uowManager;
        _errorLogMailSender = errorLogMailSender;
        _stringLocalizer = stringLocalizer;

        JobDetail = JobBuilder
            .Create<DatabaseHealthCheckJob>()
            .WithIdentity(nameof(DatabaseHealthCheckJob))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity($"{nameof(DatabaseHealthCheckJob)}Trigger")
            .WithCronSchedule("0 0/30 * * * ?")
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        try
        {
            var tenants = await GetTenantsAsync();
            var batches = CreateBatches(tenants, BatchSize);
            var failedTenants = new List<Tenant>();

            foreach (var batch in batches)
            {
                var batchTasks = batch.Select(tenant =>
                    ProcessWithRetry(
                        () => CheckTenantDatabaseAsync(tenant, failedTenants),
                        MaxRetries
                    )
                );
                await Task.WhenAll(batchTasks.Take(MaxDegreeOfParallelism));
            }

            if (failedTenants.Count > 0)
            {
                var subject = _stringLocalizer.GetString("Logs:DbHealthCheckMail:Subject").Value;

                var body = new StringBuilder();
                body.AppendLine(
                    """
                        <p>Dear Admin,</p>
                        <p>The following tenants have encountered database connection failures during the health check process:</p>
                        <p><strong>Tenant Name: Tenant ID</strong></p>
                        <p>-----------------------------------</p>               
                    """
                );
                foreach (var tenant in failedTenants)
                {
                    body.AppendLine($"<strong>{tenant.Name} : {tenant.Id}</strong>");
                }
                body.AppendLine(
                    """
                        <p>-----------------------------------</p> 
                        <p>Please take immediate action to resolve the issue.</p>
                        <p>Thank you,<br>Admin</p>
                    """
                );

                await _errorLogMailSender.SendCriticalLogMailAsync(subject, body.ToString());
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error occurred during database health check job execution");
        }
    }

    private IEnumerable<IEnumerable<Tenant>> CreateBatches(Tenant[] tenants, int batchSize)
    {
        for (var i = 0; i < tenants.Length; i += batchSize)
        {
            yield return tenants.Skip(i).Take(batchSize);
        }
    }

    private async Task<Tenant[]> GetTenantsAsync()
    {
        using var uow = _uowManager.Begin(requiresNew: true);
        try
        {
            var tenants = await _tenantRepository.GetListAsync();
            await uow.CompleteAsync();
            return tenants.ToArray();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error retrieving tenant list");
            throw;
        }
    }

    private async Task ProcessWithRetry(Func<Task> operation, int maxRetries)
    {
        for (var i = 0; i < maxRetries; i++)
        {
            try
            {
                await operation();
                return;
            }
            catch (Exception ex) when (i < maxRetries - 1)
            {
                _logger.Warning(
                    ex,
                    "Retrying operation ({RetryCount}/{MaxRetries})",
                    i + 1,
                    maxRetries
                );
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Operation failed after maximum retries");
                return;
            }
        }
    }

    private async Task CheckTenantDatabaseAsync(Tenant tenant, IList<Tenant> failedTenants)
    {
        using var tenantScope = _currentTenant.Change(tenant.Id);
        using var uow = _uowManager.Begin(requiresNew: true, isTransactional: false);

        try
        {
            var dbContext = await _dbContextProvider.GetDbContextAsync();
            using var cts = new CancellationTokenSource(
                TimeSpan.FromSeconds(ConnectionTimeoutInSecond)
            );
            var canConnect = await dbContext.Database.CanConnectAsync(cts.Token);

            if (!canConnect)
            {
                _logger.Fatal(
                    "Database connection failed for tenant {TenantName} (ID: {TenantId})",
                    tenant.Name,
                    tenant.Id
                );

                failedTenants.Add(tenant);
            }

            await uow.CompleteAsync();
        }
        catch (Exception ex)
        {
            _logger.Fatal(
                ex,
                "Error checking database connection for tenant {TenantName} (ID: {TenantId})",
                tenant.Name,
                tenant.Id
            );
            failedTenants.Add(tenant);
        }
    }
}
