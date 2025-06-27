using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Trips;

public class TripDeliveryInfoPrintDto
{
    public required string TripId { get; set; }
    public required string DriverName { get; set; }
    public DateTime DeliveryDate { get; set; }
    public string? ETA { get; set; }
    public List<DeliveryAddressPrintDto> DeliveryAddresses { get; set; } = [];
}
