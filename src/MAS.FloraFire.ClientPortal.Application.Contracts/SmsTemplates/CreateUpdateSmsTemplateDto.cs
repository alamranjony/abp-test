using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.SmsTemplates;

public class CreateUpdateSmsTemplateDto
{
    [Required]
    [StringLength(50)]
    public required string SystemName { get; set; }

    [Required]
    [StringLength(50)]
    public required string DisplayName { get; set; }

    [Required]
    [StringLength(500)]
    public required string TemplateContent { get; set; }
}
