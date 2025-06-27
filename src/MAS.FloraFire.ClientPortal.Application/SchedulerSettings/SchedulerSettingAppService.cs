using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Quartz;
using Quartz.Impl.Matchers;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.SchedulerSettings;

[Authorize(ClientPortalPermissions.SchedulerSettings.Default)]
public class SchedulerSettingAppService : ClientPortalAppService, ISchedulerSettingAppService
{
    #region Fields

    private readonly IScheduler _scheduler;
    private readonly IRepository<SchedulerSetting> _schedulerSettingRepository;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public SchedulerSettingAppService(
        IScheduler scheduler,
        IRepository<SchedulerSetting> repository,
        IAuditLogAppService auditLogAppService
    )
    {
        _scheduler = scheduler;
        _schedulerSettingRepository = repository;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Methods

    private async Task<IList<string>> GetJobNamesListAsync()
    {
        var jobKeys = await _scheduler.GetJobKeys(
            GroupMatcher<JobKey>.GroupEquals(SchedulerDefaults.JobGroupDefaultValue)
        );

        return jobKeys.Select(jobKey => jobKey.Name).ToList();
    }

    private async Task CreateAsync(CreateUpdateSchedulerSettingDto input)
    {
        await _schedulerSettingRepository.InsertAsync(
            new SchedulerSetting { Name = input.Name, IsEnabled = input.IsEnabled }
        );
    }

    public async Task<IList<SchedulerSettingDto>> GetSchedulerSettingsListAsync()
    {
        var jobNames = await GetJobNamesListAsync();

        var schedulerSettings = (await _schedulerSettingRepository.GetListAsync()).ToDictionary(
            s => s.Name,
            s => s.IsEnabled
        );

        return jobNames
            .Select(jobName => new SchedulerSettingDto
            {
                Name = jobName,
                IsEnabled = schedulerSettings.TryGetValue(jobName, out var isEnabled) && isEnabled,
            })
            .ToList();
    }

    public async Task SaveSchedulerSettingsAsync(IList<CreateUpdateSchedulerSettingDto> input)
    {
        var schedulerSettings = (await _schedulerSettingRepository.GetListAsync()).ToDictionary(s =>
            s.Name
        );

        foreach (var settingDto in input)
        {
            if (schedulerSettings.TryGetValue(settingDto.Name, out var setting))
            {
                if (setting.IsEnabled != settingDto.IsEnabled)
                {
                    setting.IsEnabled = settingDto.IsEnabled;
                    await _schedulerSettingRepository.UpdateAsync(setting);
                }
            }
            else
            {
                await CreateAsync(settingDto);
            }
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Scheduler Settings Updated"
        );
    }

    #endregion
}
