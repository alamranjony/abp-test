using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchDetailDto : EntityDto<Guid>
{
    public required string BatchNo { get; set; }
    public Guid StoreId { get; set; }
    public decimal BatchTotalAmount { get; set; }
    public decimal FulfilledAmount { get; set; }
    public decimal DueAmount { get; set; }
    public Guid PaymentTransactionCodeId { get; set; }
    public DateTime TransactionDate { get; set; }
    public List<BatchAccountDto> BatchAccounts { get; set; } = [];
}
