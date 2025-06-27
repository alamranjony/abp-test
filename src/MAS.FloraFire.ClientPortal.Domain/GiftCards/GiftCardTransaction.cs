using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public class GiftCardTransaction : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public Guid? GiftCardId { get; set; }
        public DateTime? Date { get; set; }
        public Guid? TransactionId { get; set; }
        public GiftCardActionType? GiftCardActionType { get; set; }
        public decimal UsedAmount { get; set; }
        public decimal StartingAmount { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
    }
}
