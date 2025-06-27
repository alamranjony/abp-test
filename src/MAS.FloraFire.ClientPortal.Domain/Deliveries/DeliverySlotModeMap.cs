using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotModeMap : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? DeliverySlotId { get; set; }
        public Guid? DeliveryModeId { get; set; }
        public Guid? TenantId { get; set; }
    }
}
