using System;
using MAS.FloraFire.ClientPortal.Payment;

namespace MAS.FloraFire.ClientPortal.Orders;

public class RefundPaymentDto
{
    public PaymentMethod PaymentMethod { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal PaymentMethodAdditionalFee { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid OrderId { get; set; }
    public Guid? ParentOrderId { get; set; }
    public Guid PaymentHistoryId { get; set; }
    public OrderType OrderType { get; set; }
}
