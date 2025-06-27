using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public class CreateUpdateGiftCardDto
    {
        public Guid? TenantId { get; set; }

        [Required]
        public GiftCardType GiftCardType { get; set; }

        [Required]
        [StringLength(50)]
        public required string CardNumber { get; set; }
        public Guid? ReasonValueId { get; set; }

        [StringLength(500)]
        public string? CustomerName { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpirationDate { get; set; }

        [Required]
        public GiftCardStatus GiftCardStatus { get; set; }
        public decimal Balance { get; set; }
    }
}
