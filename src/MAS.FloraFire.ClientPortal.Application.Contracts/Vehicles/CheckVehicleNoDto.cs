using System;

namespace MAS.FloraFire.ClientPortal.Vehicles;

public class CheckVehicleNoDto
{
    public required string VehicleNo { get; set; }
    public Guid? VehicleId { get; set; }
}
