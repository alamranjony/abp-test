using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.TenantEmailSettings;

public interface ITenantEmailSettingsAppService : IApplicationService
{
    Task SaveTenantEmailSettingsAsync(CreateUpdateTenantEmailSettingsDto input);
    Task<TenantEmailSettingsDto> GetTenantEmailSettingsAsync();
    Task SendTestMailAsync(SendTestMailDto sendTestMailDto);
}
