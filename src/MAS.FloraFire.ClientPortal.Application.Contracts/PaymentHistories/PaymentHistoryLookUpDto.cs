using System;
using MAS.FloraFire.ClientPortal.Payment;

namespace MAS.FloraFire.ClientPortal.PaymentHistories;

public class PaymentHistoryLookUpDto
{
    public Guid Id { get; set; }
    public string? TransactionId { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public decimal AmountCharged { get; set; }
    public decimal PaymentMethodAdditionalFee { get; set; }
    public string? CheckNumber { get; set; }
    public string? GiftCardNumber { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public Guid OrderId { get; set; }
    public bool IsRefunded { get; set; }
}
