using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryModeDateMap : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid DeliveryModeId { get; set; }
    public DeliveryMode? DeliveryMode { get; set; }
    public DateTime DeliveryDate { get; set; }
    public Guid? TenantId { get; set; }
}
