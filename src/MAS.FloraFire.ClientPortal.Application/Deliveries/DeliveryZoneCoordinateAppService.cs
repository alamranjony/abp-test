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
    public class DeliveryZoneCoordinateAppService
        : CrudAppService<
            DeliveryZoneCoordinate,
            DeliveryZoneCoordinateDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateDeliveryZoneCoordinateDto
        >,
            IDeliveryZoneCoordinateAppService
    {
        public DeliveryZoneCoordinateAppService(
            IRepository<DeliveryZoneCoordinate, Guid> repository
        )
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.DeliveryZones.Default;
            GetListPolicyName = ClientPortalPermissions.DeliveryZones.Default;
            CreatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.DeliveryZones.Delete;
        }

        public async Task<IList<DeliveryZoneCoordinateDto>> GetCoordinatesByDeliveryZoneAsync(
            Guid deliveryZoneId
        )
        {
            var coordinates = await Repository.GetQueryableAsync();
            var result = await coordinates
                .Where(c => c.DeliveryZoneId == deliveryZoneId)
                .OrderBy(c => c.DisplayOrder)
                .Select(c => ObjectMapper.Map<DeliveryZoneCoordinate, DeliveryZoneCoordinateDto>(c))
                .ToListAsync();

            return result;
        }
    }
}
