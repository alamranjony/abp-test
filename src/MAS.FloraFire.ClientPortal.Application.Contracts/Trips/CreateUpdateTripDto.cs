using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.DeliveryManagement;

namespace MAS.FloraFire.ClientPortal.Trips;

public class CreateUpdateTripDto
{
    public Guid DriverId { get; set; }
    public TripStatusType TripStatusType { get; set; }
    public int NoOfDeliveries { get; set; }
    public DateTime TripDate { get; set; }
    public List<CreateUpdateTripSubOrderMapDto> CreateUpdateTripSubOrderMapDtos { get; set; } = [];
}
