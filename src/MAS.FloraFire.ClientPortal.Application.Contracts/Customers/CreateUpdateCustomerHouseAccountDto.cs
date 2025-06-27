using System;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CreateUpdateCustomerHouseAccountDto
{
    public Guid CustomerId { get; set; }
    public decimal PreviousMonthBilledAmount { get; set; }
    public decimal UnBilledCharge { get; set; }
    public decimal BilledCharge { get; set; }
    public decimal Credit { get; set; }
    public decimal Payment { get; set; }
    public decimal Balance { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal UnAppliedAmount { get; set; }
}
