using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees
{
    public class CreateUpdateEmployeeSettingsDto
    {
        [Required]
        public Guid Status { get; set; }

        [Required]
        public Guid Department { get; set; }

        [Required]
        public Guid Role { get; set; }

        [Required]
        public Guid ContactPersonRelation { get; set; }
    }
}
