using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliveryZoneCoordinate : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? DeliveryZoneId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int DisplayOrder { get; set; }
        public Guid? TenantId { get; set; }
    }
}
