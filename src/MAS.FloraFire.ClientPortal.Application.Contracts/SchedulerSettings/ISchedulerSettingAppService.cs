using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.SchedulerSettings;

public interface ISchedulerSettingAppService : IApplicationService
{
    Task<IList<SchedulerSettingDto>> GetSchedulerSettingsListAsync();
    Task SaveSchedulerSettingsAsync(IList<CreateUpdateSchedulerSettingDto> input);
}
