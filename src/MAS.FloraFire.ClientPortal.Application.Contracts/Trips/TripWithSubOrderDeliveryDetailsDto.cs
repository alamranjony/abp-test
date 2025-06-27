using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.DeliveryManagement;

namespace MAS.FloraFire.ClientPortal.Trips;

public class TripWithSubOrderDeliveryDetailsDto
{
    public Guid DriverId { get; set; }
    public Guid? VehicleId { get; set; }
    public TripStatusType TripStatusType { get; set; }
    public DateOnly TripDate { get; set; }
    public List<DeliverySlotSubOrderMapDto> DeliverySlotSubOrderMapDtos { get; set; } = [];
}
