using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchInvoice : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string TransactionNumber { get; set; }
    public string? CardNumber { get; set; }
    public string? CheckNumber { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AppliedAmount { get; set; }
    public Guid BatchAccountId { get; set; }
    public Guid? TenantId { get; set; }
}
