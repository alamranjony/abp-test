using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class CreateUpdateBatchAccountDto
{
    public required string CustomerNo { get; set; }
    public string? CheckNo { get; set; }
    public string? CardNo { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal TotalAppliedAmount { get; set; }
    public string? Note { get; set; }
    public Guid BatchDetailId { get; set; }
    public List<CreateUpdateBatchInvoiceDto> CreateUpdateBatchInvoiceDtos { get; set; } = [];
}
