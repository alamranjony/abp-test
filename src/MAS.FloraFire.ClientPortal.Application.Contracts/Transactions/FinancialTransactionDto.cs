using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Transactions;

public class FinancialTransactionDto : AuditedEntityDto<Guid>, IMultiTenant
{
    private string? _transactionTypeName;
    private string? _accountingStatusName;
    public required string TransactionNumber { get; set; }
    public Guid? CustomerId { get; set; }
    public int? OrderNumber { get; set; }
    public TransactionType TransactionType { get; set; }
    public DateTime TransactionDate { get; set; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DueAmount { get; set; }
    public Guid? TenantId { get; set; }
    public decimal NetAmount { get; set; }
    public DateTime LastPaymentDate { get; set; }
    public decimal InvoiceAmount { get; set; }
    public bool IsFinancialChargeTransaction { get; set; }
    public bool IsSelected { get; set; }
    public string TransactionTypeName
    {
        get => _transactionTypeName ?? TransactionType.GetEnumDescription(true);
        set => _transactionTypeName = value;
    }
    public AccountingStatus AccountingStatus { get; set; }
    public string AccountingStatusName
    {
        get => _accountingStatusName ?? AccountingStatus.GetEnumDescription(true);
        set => _accountingStatusName = value;
    }
}
