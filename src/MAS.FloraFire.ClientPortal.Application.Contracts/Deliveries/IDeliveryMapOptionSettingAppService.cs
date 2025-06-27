using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public interface IDeliveryMapOptionSettingAppService : IApplicationService
    {
        Task SaveDeliveryMapOptionSettingAsync(CreateUpdateDeliveryMapOptionSettingDto input);
        Task<DeliveryMapOptionSettingDto> GetDeliveryMapOptionSettingAsync();
    }
}
