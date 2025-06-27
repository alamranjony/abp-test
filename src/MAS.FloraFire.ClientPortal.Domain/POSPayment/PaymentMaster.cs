using System;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Payment;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class PaymentMaster : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public Guid? TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public required Customer Customer { get; set; }
    public PaymentMethod PaymentTypeId { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal LeftAmount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Note { get; set; }
    public bool IsDeleted { get; set; }
    public string? CheckNo { get; set; }
}
