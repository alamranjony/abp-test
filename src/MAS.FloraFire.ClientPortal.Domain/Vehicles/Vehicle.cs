using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Vehicles
{
    public class Vehicle : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public required string VehicleNo { get; set; }
        public required string LicensePlate { get; set; }
        public required string Name { get; set; }
        public required string VIN { get; set; }
        public required string Model { get; set; }
        public double Mileage { get; set; }
        public Guid StatusValueId { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? MaintenanceDue { get; set; }
        public Guid? TenantId { get; set; }
    }
}
