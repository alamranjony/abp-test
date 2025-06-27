using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Payment;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class CreateUpdatePaymentMasterDto
{
    public Guid CustomerId { get; set; }
    public CustomerDto? Customer { get; set; }
    public PaymentMethod PaymentTypeId { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal? PaymentMethodAdditionalFee { get; set; }
    public decimal LeftAmount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Note { get; set; }
    public string? CheckNo { get; set; }
    public string? CardNo { get; set; }
    public string? ResponseCode { get; set; }
    public string? AuthorizationCode { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? ResponseMessage { get; set; }
    public string? TransactionId { get; set; }
    public string? CardType { get; set; }
    public string? CardBrandTransactionId { get; set; }
    public string? Token { get; set; }
    public List<CreateUpdatePaymentDetailsDto> PaymentDetails { get; set; } = [];
}
