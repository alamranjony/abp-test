using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotCutOff : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid DeliverySlotId { get; set; }
        public TimeSpan Time { get; set; }
        public string? Period { get; set; }
        public Guid? TenantId { get; set; }
    }
}
