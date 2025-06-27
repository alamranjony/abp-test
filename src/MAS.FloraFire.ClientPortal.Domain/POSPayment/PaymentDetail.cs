using System;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class PaymentDetail : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public Guid PaymentMasterId { get; set; }
    public required string TransactionNumber { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public bool IsDeleted { get; set; }
    public Guid? TenantId { get; set; }
}
