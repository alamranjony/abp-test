using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using MAS.FloraFire.ClientPortal.Defaults;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using Volo.Abp.Timing;
using Task = System.Threading.Tasks.Task;

namespace MAS.FloraFire.ClientPortal.IdentitySessions;

public class IdentitySessionsWorker : QuartzBackgroundWorkerBase
{
    private readonly IRepository<Tenant, Guid> _tenantRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IIdentitySessionManager _identitySessionManager;
    private readonly IClock _clock;

    public IdentitySessionsWorker(
        IRepository<Tenant, Guid> tenantRepository,
        ICurrentTenant currentTenant,
        IIdentitySessionManager identitySessionManager,
        IClock clock
    )
    {
        JobDetail = JobBuilder
            .Create<IdentitySessionsWorker>()
            .WithIdentity(nameof(IdentitySessionsWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(IdentitySessionsWorker))
            .WithCronSchedule(IdentitySessionDefaults.IdentitySessionsWorkerCronSchedule)
            .Build();

        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _identitySessionManager = identitySessionManager;
        _clock = clock;
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        var timezoneInfo = TimeZoneInfo.FindSystemTimeZoneById(
            IdentitySessionDefaults.EasternStandardTimeZone
        );
        var currentTime = TimeZoneInfo.ConvertTime(_clock.Now, timezoneInfo);
        if (!(currentTime.Hour == 0 && currentTime.Minute == 0))
            return;

        var tenants = await _tenantRepository.GetListAsync();

        try
        {
            int batchSize = 10;
            for (int i = 0; i < tenants.Count; i += batchSize)
            {
                var batches = tenants.Skip(i * batchSize).Take(batchSize);
                var tasks = batches.Select(async tenant =>
                {
                    using (_currentTenant.Change(tenant.Id))
                    {
                        await _identitySessionManager.ResetAllUserSessions();
                    }
                });
                await Task.WhenAll(tasks);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
