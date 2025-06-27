using System;
using MAS.FloraFire.ClientPortal.Stores;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditLog : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid AuditTypeId { get; set; }
    public required string Comment { get; set; }
    public required string IpAddress { get; set; }
    public string? EntityName { get; set; }
    public Guid? EntityId { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? TenantId { get; set; }
    public virtual AuditType? AuditType { get; set; }
    public virtual Store? Store { get; set; }
}
