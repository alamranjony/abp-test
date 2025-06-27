using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public class CreateUpdateDeliveryMapOptionSettingDto
    {
        public Guid? TenantId { get; }

        [Required]
        public string ApiKey { get; set; } = string.Empty;
    }
}
