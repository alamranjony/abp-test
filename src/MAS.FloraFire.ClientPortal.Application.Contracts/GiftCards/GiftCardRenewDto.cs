using System;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public class GiftCardRenewDto
    {
        public decimal RenewalAmount { get; set; }
        public DateTime ExtendedTillDate { get; set; }
        public Guid GiftCardId { get; set; }
    }
}
