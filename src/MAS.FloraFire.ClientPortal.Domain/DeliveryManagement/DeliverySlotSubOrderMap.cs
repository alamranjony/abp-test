using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DeliverySlotSubOrderMap : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid SubOrderId { get; set; }
    public Guid SlotId { get; set; }
    public string? SlotName { get; set; }
    public Guid? TripId { get; set; }
    public DateTime DeliveryDate { get; set; }
    public Guid? TenantId { get; set; }
}
