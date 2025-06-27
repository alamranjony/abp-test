using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public interface IDeliveryControlAppService : IApplicationService
{
    Task<DeliveryControlDto> GetDeliverySlotListAsync(
        FilterPagedAndSortedDeliveryControlResultRequestDto input
    );
}
