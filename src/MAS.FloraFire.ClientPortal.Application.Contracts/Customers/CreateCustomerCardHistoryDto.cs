using System;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CreateCustomerCardHistoryDto
{
    public Guid CustomerId { get; set; }
    public Guid? TenantId { get; set; }
    public string CardType { get; set; } = string.Empty;
    public string MaskedCardNumber { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
