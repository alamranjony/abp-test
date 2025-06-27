using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.TransactionTypeCategories;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchDetail : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public int BatchNo { get; set; }
    public Guid StoreId { get; set; }
    public decimal BatchTotalAmount { get; set; }
    public decimal FulfilledAmount { get; set; }
    public decimal DueAmount { get; set; }
    public Guid PaymentTransactionCodeId { get; set; }
    public DateTime TransactionDate { get; set; }
    public PaymentTransactionCode? PaymentTransactionCode { get; set; }
    public List<BatchAccount> BatchAccounts { get; set; } = [];
    public Guid? TenantId { get; set; }
}
