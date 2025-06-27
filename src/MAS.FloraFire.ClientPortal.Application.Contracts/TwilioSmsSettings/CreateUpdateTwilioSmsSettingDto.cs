using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public class CreateUpdateTwilioSmsSettingDto
    {
        public Guid? TenantId { get; set; }

        [Required]
        public required string AccountSID { get; set; }

        [Required]
        public required string AuthToken { get; set; }

        [Required]
        public required string FromPhoneNumber { get; set; }
    }
}
