using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Vehicles
{
    public class CreateUpdateVehicleDto
    {
        public required string VehicleNo { get; set; }
        public required string LicensePlate { get; set; }
        public required string Name { get; set; }
        public required string VIN { get; set; }
        public required string Model { get; set; }
        public Guid StatusValueId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpirationDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? MaintenanceDue { get; set; }
        public double Mileage { get; set; }
    }
}
