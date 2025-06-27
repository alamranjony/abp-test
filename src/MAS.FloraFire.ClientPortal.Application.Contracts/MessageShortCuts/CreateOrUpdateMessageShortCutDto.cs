using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.MessageShortCuts
{
    public class CreateOrUpdateMessageShortCutDto
    {
        public Guid? TenantId { get; set; }

        [Required]
        [StringLength(20)]
        public required string ShortCut { get; set; }

        [Required]
        public required string Description { get; set; }
    }
}
