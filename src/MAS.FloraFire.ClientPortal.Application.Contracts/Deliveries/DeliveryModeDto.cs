using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliveryModeDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public required string Name { get; set; }
        public List<DeliverySlotDto> DeliverySlots { get; set; } = [];
        public Guid? TenantId { get; set; }
    }
}
