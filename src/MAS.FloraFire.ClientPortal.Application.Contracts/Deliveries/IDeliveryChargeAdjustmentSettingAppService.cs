using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public interface IDeliveryChargeAdjustmentSettingAppService : IApplicationService
{
    Task SaveDeliveryChargeAdjustmentSettingAsync(DeliveryChargeAdjustmentSettingDto input);
    Task<DeliveryChargeAdjustmentSettingDto> GetDeliveryChargeAdjustmentSettingAsync();
}
