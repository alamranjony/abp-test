using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.TenantEmailSettings;

public class TenantEmailSettingsDto
{
    [Required]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    public string DefaultFromAddress { get; set; } = string.Empty;
    public string? DefaultFromDisplayName { get; set; }
}
