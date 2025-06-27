using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.TenantEmailSettings;

public class CreateUpdateTenantEmailSettingsDto
{
    [Required]
    [MaxLength(255)]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string DefaultFromAddress { get; set; } = string.Empty;
    public string DefaultFromDisplayName { get; set; } = string.Empty;
}
