using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public interface ITwilioSmsSettingAppService : IApplicationService
    {
        Task SaveTwilioSmsSettingsAsync(CreateUpdateTwilioSmsSettingDto input);
        Task<TwilioSmsSettingDto> GetTwilioSmsSettingsAsync();
        Task<TwilioSmsSettingDto> GetGlobalTwilioSmsSettingsAsync();
    }
}
