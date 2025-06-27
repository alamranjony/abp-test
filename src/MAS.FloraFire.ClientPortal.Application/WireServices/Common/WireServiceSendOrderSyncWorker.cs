using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;

namespace MAS.FloraFire.ClientPortal.WireServices.Common;

public class WireServiceSendOrderSyncWorker : QuartzBackgroundWorkerBase
{
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;

    public WireServiceSendOrderSyncWorker(IWireServiceSyncOrderService wireServiceSyncOrderService)
    {
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        JobDetail = JobBuilder
            .Create<WireServiceSendOrderSyncWorker>()
            .WithIdentity(nameof(WireServiceSendOrderSyncWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(WireServiceSendOrderSyncWorker))
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(OrderSyncDefaults.WireServiceSendOrderSyncInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _wireServiceSyncOrderService.PublishOrdersAsync();
    }
}
