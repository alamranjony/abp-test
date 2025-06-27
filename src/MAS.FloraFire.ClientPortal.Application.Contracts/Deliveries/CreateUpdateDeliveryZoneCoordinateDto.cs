using System;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class CreateUpdateDeliveryZoneCoordinateDto
    {
        public Guid? DeliveryZoneId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int DisplayOrder { get; set; }
        public Guid? TenantId { get; set; }
    }
}
