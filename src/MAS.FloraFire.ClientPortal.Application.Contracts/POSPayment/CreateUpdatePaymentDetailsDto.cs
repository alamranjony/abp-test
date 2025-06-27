using System;
using MAS.FloraFire.ClientPortal.Orders;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class CreateUpdatePaymentDetailsDto
{
    public Guid? PaymentMasterId { get; set; }
    public required string TransactionNumber { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
}
