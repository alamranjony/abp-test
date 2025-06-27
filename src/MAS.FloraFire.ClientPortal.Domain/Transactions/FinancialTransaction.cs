using System;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Transactions;

public class FinancialTransaction : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string TransactionNumber { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? OrderId { get; set; }
    public TransactionType TransactionType { get; set; }
    public DateTime TransactionDate { get; set; }
    public Guid? TransactionValueTypeId { get; set; }
    public string? Note { get; set; }
    public int ReferenceNumber { get; init; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DueAmount { get; set; }
    public bool IsHouseAccountTransaction { get; set; }
    public bool IsFinancialChargeTransaction { get; set; }
    public AccountingStatus AccountingStatus { get; set; }
    public Guid? TenantId { get; set; }
    public Customer? Customer { get; set; }
    public Order? Order { get; set; }
    public DateTime? PostDate { get; set; }
}
