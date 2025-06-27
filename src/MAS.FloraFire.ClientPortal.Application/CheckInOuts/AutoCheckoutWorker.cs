using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;

public class AutoCheckoutWorker : QuartzBackgroundWorkerBase
{
    private readonly ICheckInOutService _checkInOutService;

    public AutoCheckoutWorker(ICheckInOutService checkInOutService)
    {
        JobDetail = JobBuilder
            .Create<AutoCheckoutWorker>()
            .WithIdentity(nameof(AutoCheckoutWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(AutoCheckoutWorker))
            .WithSimpleSchedule(s =>
                s.WithIntervalInHours(CheckInOutDefaults.AutoCheckoutInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();

        _checkInOutService = checkInOutService;
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _checkInOutService.AutoCheckoutEmployee();
    }
}
