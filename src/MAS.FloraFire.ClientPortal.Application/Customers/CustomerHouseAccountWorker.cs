using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Stores;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerHouseAccountWorker : QuartzBackgroundWorkerBase
{
    private readonly IRepository<Tenant, Guid> _tenantRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IClock _clock;
    private readonly ICustomerHouseAccountSchedulerService _customerHouseAccountSchedulerService;

    public CustomerHouseAccountWorker(
        IRepository<Tenant, Guid> tenantRepository,
        ICurrentTenant currentTenant,
        IClock clock,
        IRepository<Store, Guid> storeRepository,
        ICustomerHouseAccountSchedulerService customerHouseAccountSchedulerService
    )
    {
        JobDetail = JobBuilder
            .Create<CustomerHouseAccountWorker>()
            .WithIdentity(nameof(CustomerHouseAccountWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(CustomerHouseAccountWorker))
            .WithCronSchedule("0 0/30 12-23 L * ? *")
            .Build();

        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _clock = clock;
        _storeRepository = storeRepository;
        _customerHouseAccountSchedulerService = customerHouseAccountSchedulerService;
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        var utcNow = _clock.Now;
        var executionTimeInUtc = new DateTime(
            utcNow.Year,
            utcNow.Month,
            utcNow.Day,
            utcNow.Hour,
            utcNow.Minute,
            0,
            DateTimeKind.Utc
        );

        var tenants = await _tenantRepository.GetListAsync();

        int batchSize = 10;
        for (int i = 0; i < tenants.Count; i += batchSize)
        {
            var batches = tenants.Skip(i * batchSize).Take(batchSize);
            var tasks = batches.Select(async tenant =>
            {
                using (_currentTenant.Change(tenant.Id))
                {
                    await ProcessAsync(executionTimeInUtc);
                }
            });
            await Task.WhenAll(tasks);
        }
    }

    private async Task ProcessAsync(DateTime executionTimeInUtc)
    {
        var firstDayOfMonth = GetFirstDayOfTheMonth(executionTimeInUtc);
        var dateTimeOffset = firstDayOfMonth - executionTimeInUtc;

        var store = await _storeRepository.GetAsync(x => x.IsPrimaryStore);
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(store.TimeZone!);

        var allTimeZones = TimeZoneInfo.GetSystemTimeZones();
        var tenantExist = allTimeZones.Any(x =>
            x.BaseUtcOffset == dateTimeOffset && x.Id == timeZone.Id
        );
        if (!tenantExist)
            return;

        await _customerHouseAccountSchedulerService.ProcessAsync(executionTimeInUtc, timeZone);
    }

    private static DateTime GetFirstDayOfTheMonth(DateTime executionTimeInUtc)
    {
        DateTime firstDayOfMonth = new DateTime(
            executionTimeInUtc.Year,
            executionTimeInUtc.Month,
            executionTimeInUtc.Day,
            0,
            0,
            0,
            DateTimeKind.Utc
        );

        if (executionTimeInUtc.Day != 1)
            firstDayOfMonth = firstDayOfMonth.AddDays(1);

        return firstDayOfMonth;
    }
}
