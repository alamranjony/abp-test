using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using MAS.FloraFire.ClientPortal.Defaults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal.Logs;

public class SendEmailAndClearErrorLogsWorker : QuartzBackgroundWorkerBase
{
    private readonly IClock _clock;
    private readonly IUnitOfWorkManager _uowManager;
    private readonly IRepository<ErrorLog> _errorRepository;
    private readonly IErrorLogMailSender _errorLogMailSender;
    private readonly IMapper _mapper;

    public SendEmailAndClearErrorLogsWorker(
        IClock clock,
        IUnitOfWorkManager uowManager,
        IRepository<ErrorLog> errorRepository,
        IErrorLogMailSender errorLogMailSender,
        IMapper mapper
    )
    {
        _clock = clock;
        _uowManager = uowManager;
        _errorRepository = errorRepository;
        _errorLogMailSender = errorLogMailSender;
        _mapper = mapper;

        JobDetail = JobBuilder
            .Create<SendEmailAndClearErrorLogsWorker>()
            .WithIdentity(nameof(SendEmailAndClearErrorLogsWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(SendEmailAndClearErrorLogsWorker))
            .WithCronSchedule("0 0 0 ? * 1")
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        var cutoffDate = _clock.Now.AddDays(-ErrorLogsDefaults.DaysToKeepErrorLogs);
        try
        {
            using (var uow = _uowManager.Begin(isTransactional: false))
            {
                var totalCount = await _errorRepository.CountAsync(e => e.TimeStamp < cutoffDate);
                if (totalCount == 0)
                {
                    return;
                }

                const int batchSize = ErrorLogsDefaults.ErrorLogBatchSize;
                var totalBatches = (int)Math.Ceiling((double)totalCount / batchSize);

                for (var batch = 0; batch < totalBatches; batch++)
                {
                    using (var batchUow = _uowManager.Begin())
                    {
                        try
                        {
                            var query = await _errorRepository.GetQueryableAsync();
                            var errorLogs = await query
                                .Where(e => e.TimeStamp < cutoffDate)
                                .OrderBy(e => e.TimeStamp)
                                .Skip(batch * batchSize)
                                .Take(batchSize)
                                .ToListAsync();

                            if (errorLogs.Count < ErrorLogsDefaults.ErrorLogMinBatchSize)
                            {
                                continue;
                            }

                            await _errorLogMailSender.SendErrorLogsAsync(
                                _mapper.Map<List<ErrorLog>, List<ErrorLogDto>>(errorLogs)
                            );

                            await _errorRepository.DeleteManyAsync(errorLogs);

                            await batchUow.CompleteAsync();
                        }
                        catch (Exception e)
                        {
                            Logger.LogError(
                                e,
                                "Failed to process batch {BatchNo} of error logs.",
                                batch + 1
                            );
                        }
                    }
                }

                await uow.CompleteAsync();
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, "Failed to process error logs in batches.");
        }
    }
}
