using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class ShippingService : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string Name { get; set; }
    public bool Status { get; set; }
    public Guid? TenantId { get; set; }
}
