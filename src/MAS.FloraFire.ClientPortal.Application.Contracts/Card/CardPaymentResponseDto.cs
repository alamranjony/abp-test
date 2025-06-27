using System;

namespace MAS.FloraFire.ClientPortal.Card;

public class CardPaymentResponseDto
{
    public Guid CustomerId { get; set; }
    public string? CardToken { get; set; }
    public string? SavedToken { get; set; }
    public decimal Amount { get; set; }
    public decimal PaymentMethodAdditionalFee { get; set; }
    public bool IsSuccess { get; set; }
    public string? ResponseCode { get; set; }
    public string? AuthorizationCode { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? ResponseMessage { get; set; }
    public string? TransactionId { get; set; }
    public string? CardType { get; set; }
    public string? CardBrandTransactionId { get; set; }
}
