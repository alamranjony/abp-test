using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class Trip : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string CustomTripId { get; set; }
    public Guid DriverId { get; set; }
    public Guid? VehicleId { get; set; }
    public TripStatusType TripStatusType { get; set; }
    public int NoOfDeliveries { get; set; }
    public DateTime? CheckedOutAt { get; set; }
    public DateTime? CheckedInAt { get; set; }
    public DateOnly TripDate { get; set; }
    public string? ETA { get; set; }
    public Guid StoreId { get; set; }
    public Guid? TenantId { get; set; }
}
