using System;

namespace MAS.FloraFire.ClientPortal.Card;

public class CardPaymentRequestDto
{
    public Guid CustomerId { get; set; }
    public string? CardToken { get; set; }
    public string? SavedToken { get; set; }
    public decimal Amount { get; set; }
    public decimal PaymentMethodAdditionalFee { get; set; }
}
