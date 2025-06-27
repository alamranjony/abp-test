using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Vehicles
{
    public class CreateUpdateVehicleSettingsDto
    {
        [Required]
        public Guid Status { get; set; }
    }
}
