using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.Common;

namespace MAS.FloraFire.ClientPortal.WireServiceShops
{
    public class CreateUpdateWireServiceShopDto
    {
        [StringLength(200)]
        [Required]
        public string? Account { get; set; }

        [StringLength(100)]
        public string? HeadquarterCode { get; set; }

        [StringLength(100)]
        [Required]
        public string? UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string? Password { get; set; }

        [StringLength(100)]
        public string? MemberCode { get; set; }

        [StringLength(200)]
        public string? InterfaceId { get; set; }

        [StringLength(500)]
        public string? ApiUrl { get; set; }

        [StringLength(200)]
        [Required]
        public string? CrossRefShopCode { get; set; }

        [StringLength(200)]
        public string? FloristAuthShopCode { get; set; }

        [Required]
        public WireService WireServiceId { get; set; } = 0;
        public bool? IsAutoForward { get; set; }
        public bool? IsConfirmReqd { get; set; }
        public bool? IsDefault { get; set; }
    }
}
