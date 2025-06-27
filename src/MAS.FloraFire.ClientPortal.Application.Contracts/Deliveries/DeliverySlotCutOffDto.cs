using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliverySlotCutOffDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? DeliverySlotId { get; set; }
        public TimeSpan Time { get; set; }
        public string? Period { get; set; }
        public Guid? TenantId { get; set; }
    }
}
