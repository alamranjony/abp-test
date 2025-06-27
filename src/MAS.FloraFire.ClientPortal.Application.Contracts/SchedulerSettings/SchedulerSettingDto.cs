using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SchedulerSettings;

public class SchedulerSettingDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; }
    public bool IsEnabled { get; set; }
}
