namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class CreateUpdateBatchInvoiceDto
{
    public required string TransactionNumber { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AppliedAmount { get; set; }
}
