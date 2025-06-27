using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditType : AggregateRoot<Guid>, IMultiTenant
{
    public required string SystemKeyWord { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public Guid? TenantId { get; set; }
}
