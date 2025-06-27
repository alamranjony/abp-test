using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Logs;

public class CreateUpdateAuditTypeDto
{
    [Required]
    [StringLength(100)]
    public string SystemKeyWord { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public bool IsActive { get; set; }
}
