using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Vehicles
{
    public class VehicleDto : AuditedEntityDto<Guid>
    {
        public required string VehicleNo { get; set; }
        public string? LicensePlate { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? VIN { get; set; }
        public string? Model { get; set; }
        public Guid StatusValueId { get; set; }
        public string? Status { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? MaintenanceDue { get; set; }
        public double Mileage { get; set; }
    }
}
