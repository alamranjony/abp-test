using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Stores;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Orders;

public class OrderProcessingWorker : QuartzBackgroundWorkerBase
{
    private readonly IRepository<Tenant, Guid> _tenantRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<DeliveryDetail, Guid> _deliveryDetailRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IClock _clock;
    private readonly ICorporateSettingAppService _corporateSettingAppService;

    public OrderProcessingWorker(
        IRepository<Tenant, Guid> tenantRepository,
        ICurrentTenant currentTenant,
        IClock clock,
        IRepository<Store, Guid> storeRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<DeliveryDetail, Guid> deliveryDetailRepository,
        ICorporateSettingAppService corporateSettingAppService
    )
    {
        JobDetail = JobBuilder
            .Create<OrderProcessingWorker>()
            .WithIdentity(nameof(OrderProcessingWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(OrderProcessingWorker))
            .WithCronSchedule("0 0/30 * * * ? *")
            .Build();

        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _clock = clock;
        _storeRepository = storeRepository;
        _subOrderRepository = subOrderRepository;
        _deliveryDetailRepository = deliveryDetailRepository;
        _corporateSettingAppService = corporateSettingAppService;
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
        var store = await _storeRepository.GetAsync(x => x.IsPrimaryStore);
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(store.TimeZone!);

        var timeAtTenant = TimeZoneInfo.ConvertTime(executionTimeInUtc, timeZone);

        if (timeAtTenant.Hour != 0 || timeAtTenant.Minute != 0 || timeAtTenant.Second != 0)
            return;

        var todaysDate = new DateTime(
            timeAtTenant.Year,
            timeAtTenant.Month,
            timeAtTenant.Day,
            0,
            0,
            0,
            DateTimeKind.Unspecified
        );

        var previousDate = todaysDate.AddDays(-1);
        var isDesignModuleActive = await _corporateSettingAppService.IsDesignModuleActiveAsync();
        var initialDeliveryStatus = isDesignModuleActive
            ? SubOrderDeliveryStatus.PackageNotReady
            : SubOrderDeliveryStatus.ToBeDelivered;

        var subOrderQuery = await _subOrderRepository.GetQueryableAsync();

        var suborders = await _subOrderRepository.GetListAsync(x =>
            x.DeliveryCategory == DeliveryCategory.Recipient
            && x.DeliveryStatus == initialDeliveryStatus
            && x.DeliveryDetail != null
            && x.DeliveryDetail.DeliveryFromDate.Date <= previousDate
        );

        var deliveryDetailsIds = suborders.Select(x => x.DeliveryDetailId).ToList();
        var deliveryDetails = await _deliveryDetailRepository.GetListAsync(x =>
            deliveryDetailsIds.Contains(x.Id)
        );

        var deliveryDetailsToBeUpdated = new List<DeliveryDetail>();
        deliveryDetails.ForEach(item =>
        {
            if (item.DeliveryFromDate < item.DeliveryToDate)
            {
                item.DeliveryFromDate = todaysDate;
                deliveryDetailsToBeUpdated.Add(item);
            }
        });

        if (deliveryDetailsToBeUpdated.Any())
            await _deliveryDetailRepository.UpdateManyAsync(deliveryDetailsToBeUpdated);
    }
}
