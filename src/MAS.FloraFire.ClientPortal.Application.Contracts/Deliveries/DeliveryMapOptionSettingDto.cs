using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliveryMapOptionSettingDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; }
        public string? ApiKey { get; set; }
    }
}
