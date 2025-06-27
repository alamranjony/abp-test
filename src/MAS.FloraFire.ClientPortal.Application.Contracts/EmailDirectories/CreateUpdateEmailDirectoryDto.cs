using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.EmailDirectories
{
    public class CreateUpdateEmailDirectoryDto
    {
        public Guid? EntityId { get; set; }

        [Required]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public bool OptOutForMarketing { get; set; }
        public bool OptForDirectMarketing { get; set; }
        public string? EntityName { get; set; }
    }
}
