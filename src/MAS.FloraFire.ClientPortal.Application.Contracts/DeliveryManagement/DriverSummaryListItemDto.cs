using System;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DriverSummaryListItemDto
{
    public required string DriverName { get; set; }
    public string? PhoneNumber { get; set; }
    public required string VehicleModel { get; set; }
    public string? VehicleNo { get; set; }
    public string? CustomTripId { get; set; }
    public Guid DriverId { get; set; }
    public Guid? VehicleId { get; set; }
    public TripStatusType TripStatusType { get; set; }
    public int NoOfDeliveries { get; set; }
    public DateTime? CheckedOutAt { get; set; }
    public DateTime? CheckedInAt { get; set; }
    public DateOnly TripDate { get; set; }
    public string? ETA { get; set; }
}
