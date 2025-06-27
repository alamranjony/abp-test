using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DriverStatusTracker : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public DateOnly DeliveryDate { get; set; }
    public Guid DriverId { get; set; }
    public DriverStatusType DriverStatus { get; set; }
    public DateTime CheckedOutAt { get; set; }
    public DateTime? CheckedInAt { get; set; }
    public Guid TripId { get; set; }

    public Guid? TenantId { get; set; }
}
