namespace MAS.FloraFire.ClientPortal.Transactions;

public enum PaymentTransactionCodeCategory
{
    Invoice = 1,
    DebitAdjustment,
    PaymentByCheck,
    PaymentByCC,
    CreditAdjustment,
}
