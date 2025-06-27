using System;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DriverCheckOutDto
{
    public DateTime DeliveryDate { get; set; }
    public required string EmployeeId { get; set; }
    public required string Pin { get; set; }
    public required Guid VehicleId { get; set; }
    public double Mileage { get; set; }
    public Guid TripId { get; set; }
}
