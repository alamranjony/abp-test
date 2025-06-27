using MAS.FloraFire.ClientPortal.Transactions;

namespace MAS.FloraFire.ClientPortal.PaymentTransactionCodes;

public class CreateUpdatePaymentTransactionCodeDto
{
    public required string TransactionCode { get; set; }
    public required string Title { get; set; }
    public bool IsActive { get; set; }
    public PaymentTransactionCodeCategory PaymentTransactionCodeCategory { get; set; }
}
