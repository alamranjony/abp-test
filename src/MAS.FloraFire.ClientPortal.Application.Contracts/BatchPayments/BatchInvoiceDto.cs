using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchInvoiceDto : EntityDto<Guid>
{
    public required string TransactionNumber { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AppliedAmount { get; set; }
    public Guid BatchAccountId { get; set; }
}
