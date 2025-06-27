using MAS.FloraFire.ClientPortal.BatchPayments;
using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Discounts;

public class CreateUpdateBatchDetailDto
{
    public int BatchNo { get; set; }
    public Guid StoreId { get; set; }
    public decimal BatchTotalAmount { get; set; }
    public decimal FulfilledAmount { get; set; }
    public decimal DueAmount { get; set; }
    public Guid PaymentTransactionCodeId { get; set; }
    public DateTime TransactionDate { get; set; }
    public List<CreateUpdateBatchInvoiceDto> CreateUpdatBatchedInvoiceDtos { get; set; } = [];
}
