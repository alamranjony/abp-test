using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.CorporateSettings;

public interface ICorporateSettingAppService : IApplicationService
{
    Task SaveCorporateSettingAsync(CreateUpdateCorporateSettingDto input);
    Task<CorporateSettingDto> GetCorporateSettingAsync();
    Task<Guid> GetCorporateCountrySettingAsync();
    Task<InventoryTrackingType> GetInventoryTrackingLevelSettingAsync();
    Task<int> GetOrderCutOffTimeAsync();
    Task<bool> IsDesignModuleActiveAsync();
    Task<int> GetHotOrderThresholdValueAsync();
}
