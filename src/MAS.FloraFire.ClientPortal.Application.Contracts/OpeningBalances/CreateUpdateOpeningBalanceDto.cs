using System;

namespace MAS.FloraFire.ClientPortal.OpeningBalances;

public class CreateUpdateOpeningBalanceDto
{
    public Guid? StoreId { get; set; }
    public Guid? UserId { get; set; }
    public decimal Balance { get; set; }
    public Guid? TenantId { get; set; }
    public string? EmployeeId { get; set; }
    public string? Note { get; set; }
    public DateTime? ClosingDate { get; set; }
}
