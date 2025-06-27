using System;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class PaymentDetailsDto : EntityDto<Guid>, ISoftDelete
{
    public Guid PaymentMasterId { get; set; }
    public required string TransactionNumber { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public bool IsDeleted { get; set; }
}
