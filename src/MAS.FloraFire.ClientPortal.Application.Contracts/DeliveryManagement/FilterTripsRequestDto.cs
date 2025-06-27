using System.Collections.Generic;
using System;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class FilterTripsRequestDto
{
    public DateTime? DeliveryDate { get; set; }
    public List<Guid> StoreIds { get; set; } = [];
    public Guid? DriverId { get; set; }
    public TripStatusType? TripStatus { get; set; }
}
