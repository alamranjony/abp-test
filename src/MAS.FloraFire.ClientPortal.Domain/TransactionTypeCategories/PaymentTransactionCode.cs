using System;
using MAS.FloraFire.ClientPortal.Transactions;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TransactionTypeCategories;

public class PaymentTransactionCode : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string TransactionCode { get; set; }
    public required string Title { get; set; }
    public bool IsActive { get; set; }
    public PaymentTransactionCodeCategory PaymentTransactionCodeCategory { get; set; }
    public Guid? TenantId { get; set; }
}
