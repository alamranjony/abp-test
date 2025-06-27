using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.TenantEmailSettings;

public class SendTestMailDto
{
    [Required]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public required string TargetEmailAddress { get; set; }
}
