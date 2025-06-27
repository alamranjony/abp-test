using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotModeMapDto : AuditedEntityDto<Guid>
    {
        public Guid? DeliverySlotId { get; set; }
        public Guid? DeliveryModeId { get; set; }
        public Guid? TenantId { get; set; }
    }
}
