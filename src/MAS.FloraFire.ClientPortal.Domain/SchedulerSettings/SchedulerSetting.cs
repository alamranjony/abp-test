using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SchedulerSettings;

public class SchedulerSetting : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public Guid? TenantId { get; set; }
    public required string Name { get; set; }
    public bool IsEnabled { get; set; }
    public bool IsDeleted { get; set; }
}
