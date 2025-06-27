using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotModeMapAppService
        : CrudAppService<
            DeliverySlotModeMap,
            DeliverySlotModeMapDto,
            Guid,
            PagedAndSortedResultRequestDto
        >,
            IDeliverySlotModeMapAppService
    {
        public DeliverySlotModeMapAppService(IRepository<DeliverySlotModeMap, Guid> repository)
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.DeliveryZones.Default;
            GetListPolicyName = ClientPortalPermissions.DeliveryZones.Default;
            CreatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.DeliveryZones.Delete;
        }

        public async Task<IList<DeliverySlotModeMapDto>> GetAllDeliverySlotModeMapListAsync(
            Guid modeId
        )
        {
            var deliveryModeSlots = await Repository.GetListAsync(x => x.DeliveryModeId == modeId);
            return ObjectMapper.Map<List<DeliverySlotModeMap>, List<DeliverySlotModeMapDto>>(
                deliveryModeSlots
            );
        }
    }
}
