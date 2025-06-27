using System;

namespace MAS.FloraFire.ClientPortal.Customers;

public class UpdateHouseAccountConfigDto
{
    public decimal CreditLimit { get; set; }
    public StatementBillingCycle StatementBillingCycle { get; set; }
    public bool LateFeeChargeable { get; set; }
    public Guid? TermsCodeId { get; set; }
}
