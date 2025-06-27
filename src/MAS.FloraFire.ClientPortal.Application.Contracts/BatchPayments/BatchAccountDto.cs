using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchAccountDto
{
    public Guid Id { get; set; }
    public required string CustomerNo { get; set; }
    public required string CustomerName { get; set; }
    public string? CheckNo { get; set; }
    public string? CardNo { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal TotalAppliedAmount { get; set; }
    public decimal LeftAmount { get; set; }
    public string? Note { get; set; }
    public Guid BatchDetailId { get; set; }
    public List<BatchInvoiceDto> BatchInvoices { get; set; } = [];
}
