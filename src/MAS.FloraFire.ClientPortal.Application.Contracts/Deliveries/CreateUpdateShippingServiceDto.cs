using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class CreateUpdateShippingServiceDto : FullAuditedEntityDto<Guid>, IMultiTenant
{
    public string Name { get; set; } = string.Empty;
    public bool Status { get; set; }
    public Guid? TenantId { get; set; }
}
