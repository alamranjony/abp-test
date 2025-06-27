using System;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerBalanceInfoDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public decimal Balance { get; set; }
    public Guid CustomerId { get; set; }
}
