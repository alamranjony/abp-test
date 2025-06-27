using System;
using MAS.FloraFire.ClientPortal.Transactions;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.PaymentTransactionCodes;

public class PaymentTransactionCodeDto : EntityDto<Guid>
{
    public required string TransactionCode { get; set; }
    public required string Title { get; set; }
    public bool IsActive { get; set; }
    public PaymentTransactionCodeCategory PaymentTransactionCodeCategory { get; set; }
}
