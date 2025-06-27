using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.OpeningBalances;

public class OpeningBalance : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? StoreId { get; set; }
    public Guid? UserId { get; set; }
    public decimal Balance { get; set; }
    public Guid? TenantId { get; set; }
    public DateTime? ClosingDate { get; set; }
    public string? Note { get; set; }
}
