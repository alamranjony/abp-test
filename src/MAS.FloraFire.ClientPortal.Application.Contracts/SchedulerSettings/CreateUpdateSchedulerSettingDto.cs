using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.SchedulerSettings;

public class CreateUpdateSchedulerSettingDto
{
    [Required]
    [StringLength(500)]
    public string Name { get; set; }

    public bool IsEnabled { get; set; }

    public Guid? TenantId { get; set; }
}
