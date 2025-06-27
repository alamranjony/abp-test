using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class CreateUpdateDeliveryModeDto
    {
        public Guid? Id { get; set; }

        [Required]
        [StringLength(200)]
        public required string Name { get; set; }
        public Guid? TenantId { get; set; }
        public List<DeliverySlotModeMapDto>? DeliverySlotModeMaps { get; set; } = [];
    }
}
