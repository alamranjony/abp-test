using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotZoneMapAppService
        : CrudAppService<
            DeliverySlotZoneMap,
            DeliverySlotZoneMapDto,
            Guid,
            PagedAndSortedResultRequestDto
        >,
            IDeliverySlotZoneMapAppService
    {
        public DeliverySlotZoneMapAppService(IRepository<DeliverySlotZoneMap, Guid> repository)
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.DeliveryZones.Default;
            GetListPolicyName = ClientPortalPermissions.DeliveryZones.Default;
            CreatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.DeliveryZones.Delete;
        }

        public async Task<IList<DeliverySlotZoneMapDto>> GetAllDeliverySlotZoneMapListAsync(
            Guid slotId
        )
        {
            var queryable = await Repository.GetQueryableAsync();
            var deliverySlotZones = await queryable
                .Where(x => x.SlotId == slotId)
                .Select(x => ObjectMapper.Map<DeliverySlotZoneMap, DeliverySlotZoneMapDto>(x))
                .ToListAsync();

            return deliverySlotZones;
        }
    }
}
