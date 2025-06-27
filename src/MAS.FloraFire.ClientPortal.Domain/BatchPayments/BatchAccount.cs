using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchAccount : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public int CustomerNo { get; set; }
    public string? CheckNo { get; set; }
    public string? CardNo { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal TotalAppliedAmount { get; set; }
    public decimal LeftOverAmount { get; set; }
    public string? Note { get; set; }
    public Guid BatchDetailId { get; set; }
    public List<BatchInvoice> BatchInvoices { get; set; } = [];

    public Guid? TenantId { get; set; }
}
