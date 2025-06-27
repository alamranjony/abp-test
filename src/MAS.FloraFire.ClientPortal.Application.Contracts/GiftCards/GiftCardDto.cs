using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public class GiftCardDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public GiftCardType GiftCardType { get; set; }
        public required string CardNumber { get; set; }
        public Guid? ReasonValueId { get; set; }
        public string? Reason { get; set; }
        public string? CustomerName { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public GiftCardStatus GiftCardStatus { get; set; }
        public decimal Balance { get; set; }
        public decimal StartingAmount { get; set; }
        public bool IsDeleted { get; set; }
        public decimal AmountCharged { get; set; }
    }
}
