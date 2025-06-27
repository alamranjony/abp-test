namespace MAS.FloraFire.ClientPortal.Trips;

public class DriverTripDto : TripDto
{
    public string? VehicleName { get; set; }
    public string? VIN { get; set; }
    public string? VehicleModel { get; set; }
    public string? Destination { get; set; }
}
