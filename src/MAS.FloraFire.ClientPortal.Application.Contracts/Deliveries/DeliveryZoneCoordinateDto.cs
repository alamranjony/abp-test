using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class DeliveryZoneCoordinateDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? DeliveryZoneId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int DisplayOrder { get; set; }
        public Guid? TenantId { get; set; }
    }
}
