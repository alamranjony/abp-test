using System;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class PaymentMasterWithDetailsDto : EntityDto<Guid>
{
    public Guid? TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public required string CustomerName { get; set; }
    public required string Address { get; set; }
    public PaymentMethod PaymentTypeId { get; set; }
    public string PaymentTypeName => PaymentTypeId.GetEnumDescription(true);
    public decimal TotalPaidAmount { get; set; }
    public decimal LeftAmount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Note { get; set; }
    public Guid DetailId { get; set; }
    public Guid PaymentMasterId { get; set; }
    public required string TransactionNumber { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusName => PaymentStatus.GetEnumDescription(true);
    public string? CheckNo { get; set; }
}
