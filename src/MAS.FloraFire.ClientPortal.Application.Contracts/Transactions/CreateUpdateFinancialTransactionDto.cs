using System;

namespace MAS.FloraFire.ClientPortal.Transactions;

public class CreateUpdateFinancialTransactionDto
{
    public Guid? CustomerId { get; set; }
    public Guid? OrderId { get; set; }
    public TransactionType TransactionType { get; set; }
    public AccountingStatus AccountingStatus { get; set; }
    public DateTime TransactionDate { get; set; }
    public Guid? TransactionValueTypeId { get; set; }
    public string? Note { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DueAmount { get; set; }
    public bool IsHouseAccountTransaction { get; set; }
    public bool IsFinancialChargeTransaction { get; set; }
}
