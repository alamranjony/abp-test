using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Values;

public class CreateUpdateValueTypeDto
{
    [Required]
    [StringLength(128)]
    public required string Name { get; set; }
    public bool IsActive { get; set; }
    public string? ValueTypeSettingParent { get; set; }
    public string? ValueTypeSettingChild { get; set; }
}
