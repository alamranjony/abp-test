using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.MiscOrders;

public class MiscOrder : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public Guid? StoreId { get; set; }
    public required string EmployeeId { get; set; }
    public MiscOrderType OrderTypeId { get; set; }
    public string? Description { get; set; }
    public Guid ReasonId { get; set; }
    public decimal Amount { get; set; }
}
