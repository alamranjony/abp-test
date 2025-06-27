using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Products
{
    public class CreateUpdateProductSettingsDto
    {
        [Required]
        public Guid? ProductType { get; set; }

        [Required]
        public Guid? Department { get; set; }

        [Required]
        public Guid? CareCode { get; set; }
    }
}
