using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotZoneMapDto : AuditedEntityDto<Guid>
    {
        public Guid? SlotId { get; set; }
        public Guid? ZoneId { get; set; }
        public Guid? TenantId { get; set; }
    }
}
