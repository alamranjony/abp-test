using System;
using MAS.FloraFire.ClientPortal.DeliveryManagement;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Trips;

public class TripDto : AuditedEntityDto<Guid>
{
    public required string CustomTripId { get; set; }
    public Guid DriverId { get; set; }
    public required string DriverName { get; set; }
    public string? VehicleNo { get; set; }
    public Guid? VehicleId { get; set; }
    public TripStatusType TripStatusType { get; set; }
    public int NoOfDeliveries { get; set; }
    public DateTime? CheckedOutAt { get; set; }
    public DateTime? CheckedInAt { get; set; }
    public DateOnly TripDate { get; set; }
    public string? ETA { get; set; }
    public Guid StoreId { get; set; }
}
