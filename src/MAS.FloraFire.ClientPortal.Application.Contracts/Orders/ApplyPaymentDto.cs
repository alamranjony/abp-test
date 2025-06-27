using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Payment;

namespace MAS.FloraFire.ClientPortal.Orders;

public class ApplyPaymentDto
{
    public PaymentMethod PaymentMethod { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal PaymentMethodAdditionalFee { get; set; }
    public string? CheckNumber { get; set; }
    public string? GiftCardNumber { get; set; }
    public Guid CustomerId { get; set; }
    public Guid OrderId { get; set; }
    public string? AuthorizationCode { get; set; }
    public string? CardType { get; set; }
    public string? CardLastFourDigits { get; set; }
}
